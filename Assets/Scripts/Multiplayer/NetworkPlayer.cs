using UnityEngine;
using Fusion;
using Game.Core;

namespace Game.Multiplayer
{
    /// <summary>
    /// 网络玩家类，负责网络玩家的同步和输入处理
    /// </summary>
    [Networked]
    public class NetworkPlayer : NetworkBehaviour
    {
        [Networked(OnChanged = nameof(OnHealthChanged))] public int Health { get; set; } = 100;
        [Networked(OnChanged = nameof(OnScoreChanged))] public int Score { get; set; } = 0;
        [Networked] public NetworkBool IsDead { get; set; } = false;
        
        [SerializeField] private PlayerController playerController;
        [SerializeField] private HealthSystem healthSystem;
        [SerializeField] private ShootingSystem shootingSystem;
        
        private NetworkInputData inputData;
        private PlayerRef playerRef;
        
        // 输入数据结构
        public struct NetworkInputData : INetworkInput
        {
            public Vector2 movementInput;
            public NetworkBool fireInput;
            public Vector2 aimDirection;
        }
        
        private void Awake()
        {
            // 获取组件引用
            if (playerController == null)
            {
                playerController = GetComponent<PlayerController>();
            }
            
            if (healthSystem == null)
            {
                healthSystem = GetComponent<HealthSystem>();
            }
            
            if (shootingSystem == null)
            {
                shootingSystem = GetComponent<ShootingSystem>();
            }
        }
        
        public override void Spawned()
        {
            base.Spawned();
            
            playerRef = Object.InputAuthority;
            
            // 注册到NetworkManager
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.RegisterNetworkPlayer(playerRef, this);
            }
            
            // 如果是本地玩家，初始化本地控制
            if (Object.HasInputAuthority)
            {
                InitializeLocalPlayer();
            }
            
            // 订阅生命值变化事件
            if (healthSystem != null)
            {
                healthSystem.OnHealthChanged += UpdateNetworkHealth;
                healthSystem.OnDeath += HandleDeath;
            }
        }
        
        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
            
            // 从NetworkManager取消注册
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.UnregisterNetworkPlayer(playerRef);
            }
            
            // 取消订阅事件
            if (healthSystem != null)
            {
                healthSystem.OnHealthChanged -= UpdateNetworkHealth;
                healthSystem.OnDeath -= HandleDeath;
            }
        }
        
        /// <summary>
        /// 初始化本地玩家
        /// </summary>
        private void InitializeLocalPlayer()
        {
            Debug.Log("Initializing local player");
            
            // 启用本地控制
            if (playerController != null)
            {
                playerController.enabled = true;
            }
            
            // 启用射击系统
            if (shootingSystem != null)
            {
                shootingSystem.enabled = true;
            }
            
            // 设置相机跟随
            // TODO: 实现相机跟随逻辑
        }
        
        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();
            
            // 处理输入
            if (GetInput(out NetworkInputData input))
            {
                inputData = input;
                ProcessInput(inputData);
            }
        }
        
        public override void Render()
        {
            base.Render();
            
            // 在渲染帧更新视觉效果
            UpdateVisuals();
        }
        
        /// <summary>
        /// 处理玩家输入
        /// </summary>
        private void ProcessInput(NetworkInputData input)
        {
            if (IsDead || playerController == null)
            {
                return;
            }
            
            // 更新移动方向
            playerController.GetComponent<Rigidbody2D>().velocity = input.movementInput * playerController.GetMoveSpeed();
            
            // 处理射击输入
            if (input.fireInput && shootingSystem != null)
            {
                shootingSystem.Shoot();
            }
        }
        
        /// <summary>
        /// 更新视觉效果
        /// </summary>
        private void UpdateVisuals()
        {
            // TODO: 实现视觉效果更新
        }
        
        /// <summary>
        /// 更新网络生命值
        /// </summary>
        private void UpdateNetworkHealth(int currentHealth, int maxHealth)
        {
            Health = currentHealth;
        }
        
        /// <summary>
        /// 处理玩家死亡
        /// </summary>
        private void HandleDeath()
        {
            IsDead = true;
            
            // 通知GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.HandlePlayerDeath(gameObject);
            }
        }
        
        /// <summary>
        /// 处理伤害
        /// </summary>
        /// <param name="damageAmount">伤害值</param>
        /// <param name="attacker">攻击者</param>
        [Rpc(RpcSources.All, RpcTargets.All)]
        public void RPC_TakeDamage(int damageAmount, NetworkObject attacker)
        {
            if (healthSystem != null)
            {
                healthSystem.TakeDamage(damageAmount, attacker?.gameObject);
            }
        }
        
        /// <summary>
        /// 处理治疗
        /// </summary>
        /// <param name="healAmount">治疗值</param>
        [Rpc(RpcSources.All, RpcTargets.All)]
        public void RPC_Heal(int healAmount)
        {
            if (healthSystem != null)
            {
                healthSystem.Heal(healAmount);
            }
        }
        
        /// <summary>
        /// 增加分数
        /// </summary>
        /// <param name="points">分数值</param>
        [Rpc(RpcSources.All, RpcTargets.All)]
        public void RPC_AddScore(int points)
        {
            Score += points;
        }
        
        /// <summary>
        /// 玩家重生
        /// </summary>
        [Rpc(RpcSources.All, RpcTargets.All)]
        public void RPC_Respawn()
        {
            if (healthSystem != null)
            {
                healthSystem.ResetHealth();
            }
            
            IsDead = false;
        }
        
        /// <summary>
        /// 生命值变化回调
        /// </summary>
        private static void OnHealthChanged(Changed<NetworkPlayer> changed)
        {
            changed.Behaviour.OnHealthChangedClient(changed.Behaviour.Health);
        }
        
        /// <summary>
        /// 客户端生命值变化处理
        /// </summary>
        private void OnHealthChangedClient(int newHealth)
        {
            if (healthSystem != null && !Object.HasStateAuthority)
            {
                // 更新客户端生命值显示
                healthSystem.OnHealthChanged?.Invoke(newHealth, healthSystem.GetMaxHealth());
            }
        }
        
        /// <summary>
        /// 分数变化回调
        /// </summary>
        private static void OnScoreChanged(Changed<NetworkPlayer> changed)
        {
            changed.Behaviour.OnScoreChangedClient(changed.Behaviour.Score);
        }
        
        /// <summary>
        /// 客户端分数变化处理
        /// </summary>
        private void OnScoreChangedClient(int newScore)
        {
            // TODO: 更新客户端分数显示
        }
        
        /// <summary>
        /// 获取玩家引用
        /// </summary>
        /// <returns>玩家引用</returns>
        public PlayerRef GetPlayerRef()
        {
            return playerRef;
        }
        
        /// <summary>
        /// 检查是否为本地玩家
        /// </summary>
        /// <returns>是否为本地玩家</returns>
        public bool IsLocalPlayer()
        {
            return Object.HasInputAuthority;
        }
    }
}