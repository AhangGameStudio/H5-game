using UnityEngine;
using System;

namespace Game.Core
{
    /// <summary>
    /// 生命值系统类，负责处理角色的生命值、伤害计算和死亡逻辑
    /// </summary>
    public class HealthSystem : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth;
        [SerializeField] private bool isInvulnerable = false;
        [SerializeField] private float invulnerabilityDuration = 0.5f;
        
        private float invulnerabilityTimer = 0f;
        private bool isDead = false;
        
        // 事件定义
        public event Action<int, int> OnHealthChanged;
        public event Action OnDeath;
        public event Action OnDamageTaken;
        
        private void Awake()
        {
            currentHealth = maxHealth;
        }
        
        private void Update()
        {
            UpdateInvulnerability();
        }
        
        /// <summary>
        /// 更新无敌状态
        /// </summary>
        private void UpdateInvulnerability()
        {
            if (isInvulnerable)
            {
                invulnerabilityTimer += Time.deltaTime;
                if (invulnerabilityTimer >= invulnerabilityDuration)
                {
                    isInvulnerable = false;
                    invulnerabilityTimer = 0f;
                }
            }
        }
        
        /// <summary>
        /// 处理伤害
        /// </summary>
        /// <param name="damageAmount">伤害值</param>
        /// <param name="attacker">攻击者</param>
        public void TakeDamage(int damageAmount, GameObject attacker = null)
        {
            if (isDead || isInvulnerable)
            {
                return;
            }
            
            currentHealth = Mathf.Max(0, currentHealth - damageAmount);
            
            // 触发伤害事件
            OnDamageTaken?.Invoke();
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            // 设置短暂无敌
            SetInvulnerable(true);
            
            // 检查是否死亡
            if (currentHealth <= 0)
            {
                Die(attacker);
            }
        }
        
        /// <summary>
        /// 处理治疗
        /// </summary>
        /// <param name="healAmount">治疗值</param>
        public void Heal(int healAmount)
        {
            if (isDead)
            {
                return;
            }
            
            currentHealth = Mathf.Min(maxHealth, currentHealth + healAmount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
        
        /// <summary>
        /// 处理死亡
        /// </summary>
        /// <param name="killer">杀手</param>
        private void Die(GameObject killer = null)
        {
            isDead = true;
            
            // 触发死亡事件
            OnDeath?.Invoke();
            
            // 处理死亡逻辑
            HandleDeathEffects();
            
            // TODO: 添加死亡动画和效果
        }
        
        /// <summary>
        /// 处理死亡效果
        /// </summary>
        private void HandleDeathEffects()
        {
            // 禁用角色控制
            PlayerController playerController = GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.enabled = false;
            }
            
            // 禁用射击系统
            ShootingSystem shootingSystem = GetComponent<ShootingSystem>();
            if (shootingSystem != null)
            {
                shootingSystem.SetCanShoot(false);
            }
            
            // 禁用碰撞器
            Collider2D collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = false;
            }
            
            // 禁用刚体
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.isKinematic = true;
            }
        }
        
        /// <summary>
        /// 设置无敌状态
        /// </summary>
        /// <param name="invulnerable">是否无敌</param>
        public void SetInvulnerable(bool invulnerable)
        {
            isInvulnerable = invulnerable;
            if (invulnerable)
            {
                invulnerabilityTimer = 0f;
            }
        }
        
        /// <summary>
        /// 重置生命值
        /// </summary>
        public void ResetHealth()
        {
            currentHealth = maxHealth;
            isDead = false;
            isInvulnerable = false;
            invulnerabilityTimer = 0f;
            
            // 重新启用组件
            PlayerController playerController = GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.enabled = true;
            }
            
            ShootingSystem shootingSystem = GetComponent<ShootingSystem>();
            if (shootingSystem != null)
            {
                shootingSystem.SetCanShoot(true);
            }
            
            Collider2D collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = true;
            }
            
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.isKinematic = false;
            }
            
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
        
        /// <summary>
        /// 获取当前生命值
        /// </summary>
        /// <returns>当前生命值</returns>
        public int GetCurrentHealth()
        {
            return currentHealth;
        }
        
        /// <summary>
        /// 获取最大生命值
        /// </summary>
        /// <returns>最大生命值</returns>
        public int GetMaxHealth()
        {
            return maxHealth;
        }
        
        /// <summary>
        /// 检查是否死亡
        /// </summary>
        /// <returns>是否死亡</returns>
        public bool IsDead()
        {
            return isDead;
        }
        
        /// <summary>
        /// 设置最大生命值
        /// </summary>
        /// <param name="newMaxHealth">新的最大生命值</param>
        public void SetMaxHealth(int newMaxHealth)
        {
            maxHealth = newMaxHealth;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}