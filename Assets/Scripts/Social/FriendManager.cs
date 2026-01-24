using UnityEngine;
using System.Collections.Generic;
using System;

namespace Game.Social
{
    /// <summary>
    /// 好友管理器类，负责好友管理功能，包括添加、删除、邀请好友等
    /// </summary>
    public class FriendManager : MonoBehaviour
    {
        public static FriendManager Instance { get; private set; }
        
        // 好友数据结构
        public class FriendData
        {
            public string friendId;
            public string friendName;
            public bool isOnline;
            public string statusMessage;
            public DateTime lastSeen;
        }
        
        private List<FriendData> friendsList = new List<FriendData>();
        private List<string> friendRequests = new List<string>();
        
        public event Action<List<FriendData>> OnFriendsListUpdated;
        public event Action<List<string>> OnFriendRequestsUpdated;
        public event Action<FriendData> OnFriendOnlineStatusChanged;
        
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
        
        private void Start()
        {
            InitializeFriendSystem();
        }
        
        /// <summary>
        /// 初始化好友系统
        /// </summary>
        private void InitializeFriendSystem()
        {
            // 从服务器加载好友列表
            LoadFriendsList();
            
            // 从服务器加载好友请求
            LoadFriendRequests();
            
            // 注册网络事件监听器
            RegisterNetworkListeners();
        }
        
        /// <summary>
        /// 注册网络事件监听器
        /// </summary>
        private void RegisterNetworkListeners()
        {
            // TODO: 注册网络事件监听器，用于监听好友状态变化
        }
        
        /// <summary>
        /// 加载好友列表
        /// </summary>
        private void LoadFriendsList()
        {
            // TODO: 从服务器或本地存储加载好友列表
            // 模拟数据
            friendsList = new List<FriendData> {
                new FriendData { friendId = "1", friendName = "Player1", isOnline = true, statusMessage = "Playing", lastSeen = DateTime.Now },
                new FriendData { friendId = "2", friendName = "Player2", isOnline = false, statusMessage = "", lastSeen = DateTime.Now.AddHours(-2) },
                new FriendData { friendId = "3", friendName = "Player3", isOnline = true, statusMessage = "Ready to play", lastSeen = DateTime.Now }
            };
            
            // 触发好友列表更新事件
            OnFriendsListUpdated?.Invoke(friendsList);
        }
        
        /// <summary>
        /// 加载好友请求
        /// </summary>
        private void LoadFriendRequests()
        {
            // TODO: 从服务器或本地存储加载好友请求
            // 模拟数据
            friendRequests = new List<string> { "Player4", "Player5" };
            
            // 触发好友请求更新事件
            OnFriendRequestsUpdated?.Invoke(friendRequests);
        }
        
        /// <summary>
        /// 获取好友列表
        /// </summary>
        /// <returns>好友列表</returns>
        public List<FriendData> GetFriendsList()
        {
            return friendsList;
        }
        
        /// <summary>
        /// 获取好友请求列表
        /// </summary>
        /// <returns>好友请求列表</returns>
        public List<string> GetFriendRequests()
        {
            return friendRequests;
        }
        
        /// <summary>
        /// 添加好友
        /// </summary>
        /// <param name="friendName">好友名称</param>
        public void AddFriend(string friendName)
        {
            Debug.Log($"Sending friend request to {friendName}...