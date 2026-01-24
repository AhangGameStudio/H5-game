using UnityEngine;
using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using System;

namespace Game.Multiplayer
{
    /// <summary>
    /// 网络管理器类，负责网络连接管理和Photon Fusion初始化
    /// </summary>
    public class NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
    {
        public static NetworkManager Instance { get; private set; }
        
        [SerializeField] private NetworkRunner runnerPrefab;
        [SerializeField] private NetworkProjectConfig projectConfig;
        
        private NetworkRunner runner;
        private Dictionary<PlayerRef, NetworkPlayer> networkPlayers = new Dictionary<PlayerRef, NetworkPlayer>();
        
        public event Action OnConnectedToServer;
        public event Action OnDisconnectedFromServer;
        public event Action<PlayerRef> OnPlayerJoined;
        public event Action<PlayerRef> OnPlayerLeft;
        
        private void Awake()
        {
            // 实现单例模式
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化网络管理器
        /// </summary>
        public void Initialize()
        {
            // 如果runner已经存在，先销毁
            if (runner != null)
            {
                Destroy(runner.gameObject);
            }
            
            // 创建NetworkRunner实例
            runner = Instantiate(runnerPrefab);
            runner.name = "NetworkRunner";
            
            // 注册回调
            runner.AddCallbacks(this);
        }
        
        /// <summary>
        /// 连接到Photon Cloud
        /// </summary>
        public async void ConnectToServer()
        {
            if (runner == null)
            {
                Initialize();
            }
            
            Debug.Log("Connecting to Photon Cloud...");
            
            // 配置连接选项
            var startGameArgs = new StartGameArgs()
            {
                GameMode = GameMode.AutoHostOrClient,
                SessionName = "DefaultSession",
                PlayerCount = 4,
                Scene = SceneRef.FromIndex(1), // 游戏场景索引
                SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
            };
            
            // 启动游戏会话
            var result = await runner.StartGame(startGameArgs);
            
            if (result.Ok)
            {
                Debug.Log("Connected to Photon Cloud successfully!");
                OnConnectedToServer?.Invoke();
            }
            else
            {
                Debug.LogError($"Failed to connect to Photon Cloud: {result.ShutdownReason}