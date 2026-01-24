using UnityEngine;
using System.Collections.Generic;
using System;

namespace Game.Social
{
    /// <summary>
    /// 聊天系统类，负责处理游戏中的聊天功能，包括房间聊天、好友私聊和消息历史记录等
    /// </summary>
    public class ChatSystem : MonoBehaviour
    {
        public static ChatSystem Instance { get; private set; }
        
        // 消息数据结构
        public class MessageData
        {
            public string senderId;
            public string senderName;
            public string content;
            public DateTime timestamp;
            public bool isPrivate;
            public string recipientId;
        }
        
        // 聊天频道类型
        public enum ChatChannel
        {
            Global,
            Room,
            Private
        }
        
        private Dictionary<ChatChannel, List<MessageData>> chatHistory = new Dictionary<ChatChannel, List<MessageData>>();
        private Dictionary<string, List<MessageData>> privateChatHistory = new Dictionary<string, List<MessageData>>();
        
        public event Action<MessageData> OnMessageReceived;
        public event Action<ChatChannel, List<MessageData>> OnChatHistoryUpdated;
        public event Action<string, List<MessageData>> OnPrivateChatHistoryUpdated;
        
        [SerializeField] private int maxMessagesPerChannel = 100;
        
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
            InitializeChatSystem();
        }
        
        /// <summary>
        /// 初始化聊天系统
        /// </summary>
        private void InitializeChatSystem()
        {
            // 初始化聊天频道
            InitializeChatChannels();
            
            // 注册网络事件监听器
            RegisterNetworkListeners();
        }
        
        /// <summary>
        /// 初始化聊天频道
        /// </summary>
        private void InitializeChatChannels()
        {
            // 初始化全局聊天频道
            chatHistory[ChatChannel.Global] = new List<MessageData>();
            
            // 初始化房间聊天频道
            chatHistory[ChatChannel.Room] = new List<MessageData>();
        }
        
        /// <summary>
        /// 注册网络事件监听器
        /// </summary>
        private void RegisterNetworkListeners()
        {
            // TODO: 注册网络事件监听器，用于接收网络消息
        }
        
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="channel">聊天频道</param>
        /// <param name="content">消息内容</param>
        /// <param name="recipientId">接收者ID（私聊时使用）</param>
        public void SendMessage(ChatChannel channel, string content, string recipientId = null)
        {
            // 验证消息内容
            if (string.IsNullOrEmpty(content))
            {
                Debug.LogWarning("Cannot send empty message");
                return;
            }
            
            // 创建消息数据
            MessageData message = new MessageData
            {
                senderId = GetCurrentPlayerId(),
                senderName = GetCurrentPlayerName(),
                content = content,
                timestamp = DateTime.Now,
                isPrivate = channel == ChatChannel.Private,
                recipientId = recipientId
            };
            
            // 处理不同频道的消息
            switch (channel)
            {
                case ChatChannel.Global:
                    SendGlobalMessage(message);
                    break;
                case ChatChannel.Room:
                    SendRoomMessage(message);
                    break;
                case ChatChannel.Private:
                    if (!string.IsNullOrEmpty(recipientId))
                    {
                        SendPrivateMessage(message, recipientId);
                    }
                    break;
            }
        }
        
        /// <summary>
        /// 发送全局消息
        /// </summary>
        private void SendGlobalMessage(MessageData message)
        {
            // TODO: 实现发送全局消息的网络逻辑
            
            // 添加到聊天历史
            AddMessageToHistory(ChatChannel.Global, message);
            
            // 触发消息接收事件
            OnMessageReceived?.Invoke(message);
        }
        
        /// <summary>
        /// 发送房间消息
        /// </summary>
        private void SendRoomMessage(MessageData message)
        {
            // TODO: 实现发送房间消息的网络逻辑
            
            // 添加到聊天历史
            AddMessageToHistory(ChatChannel.Room, message);
            
            // 触发消息接收事件
            OnMessageReceived?.Invoke(message);
        }
        
        /// <summary>
        /// 发送私聊消息
        /// </summary>
        private void SendPrivateMessage(MessageData message, string recipientId)
        {
            // TODO: 实现发送私聊消息的网络逻辑
            
            // 添加到私聊历史
            AddPrivateMessageToHistory(message.senderId, recipientId, message);
            
            // 触发消息接收事件
            OnMessageReceived?.Invoke(message);
        }
        
        /// <summary>
        /// 添加消息到聊天历史
        /// </summary>
        private void AddMessageToHistory(ChatChannel channel, MessageData message)
        {
            if (!chatHistory.ContainsKey(channel))
            {
                chatHistory[channel] = new List<MessageData>();
            }
            
            // 添加消息到历史记录
            chatHistory[channel].Add(message);
            
            // 限制历史记录数量
            if (chatHistory[channel].Count > maxMessagesPerChannel)
            {
                chatHistory[channel].RemoveAt(0);
            }
            
            // 触发聊天历史更新事件
            OnChatHistoryUpdated?.Invoke(channel, chatHistory[channel]);
        }
        
        /// <summary>
        /// 添加私聊消息到聊天历史
        /// </summary>
        private void AddPrivateMessageToHistory(string senderId, string recipientId, MessageData message)
        {
            // 创建唯一的对话ID
            string conversationId = GetConversationId(senderId, recipientId);
            
            if (!privateChatHistory.ContainsKey(conversationId))
            {
                privateChatHistory[conversationId] = new List<MessageData>();
            }
            
            // 添加消息到历史记录
            privateChatHistory[conversationId].Add(message);
            
            // 限制历史记录数量
            if (privateChatHistory[conversationId].Count > maxMessagesPerChannel)
            {
                privateChatHistory[conversationId].RemoveAt(0);
            }
            
            // 触发私聊历史更新事件
            OnPrivateChatHistoryUpdated?.Invoke(conversationId, privateChatHistory[conversationId]);
        }
        
        /// <summary>
        /// 获取对话ID
        /// </summary>
        private string GetConversationId(string userId1, string userId2)
        {
            // 确保对话ID的唯一性，与用户ID顺序无关
            return userId1.CompareTo(userId2) < 0 ? $"{userId1}_{userId2}" : $"{userId2}_{userId1}";
        }
        
        /// <summary>
        /// 获取聊天历史记录
        /// </summary>
        /// <param name="channel">聊天频道</param>
        /// <returns>聊天历史记录</returns>
        public List<MessageData> GetChatHistory(ChatChannel channel)
        {
            if (chatHistory.ContainsKey(channel))
            {
                return chatHistory[channel];
            }
            return new List<MessageData>();
        }
        
        /// <summary>
        /// 获取私聊历史记录
        /// </summary>
        /// <param name="friendId">好友ID</param>
        /// <returns>私聊历史记录</returns>
        public List<MessageData> GetPrivateChatHistory(string friendId)
        {
            string currentUserId = GetCurrentPlayerId();
            string conversationId = GetConversationId(currentUserId, friendId);
            
            if (privateChatHistory.ContainsKey(conversationId))
            {
                return privateChatHistory[conversationId];
            }
            return new List<MessageData>();
        }
        
        /// <summary>
        /// 清空聊天历史记录
        /// </summary>
        /// <param name="channel">聊天频道</param>
        public void ClearChatHistory(ChatChannel channel)
        {
            if (chatHistory.ContainsKey(channel))
            {
                chatHistory[channel].Clear();
                OnChatHistoryUpdated?.Invoke(channel, chatHistory[channel]);
            }
        }
        
        /// <summary>
        /// 清空私聊历史记录
        /// </summary>
        /// <param name="friendId">好友ID</param>
        public void ClearPrivateChatHistory(string friendId)
        {
            string currentUserId = GetCurrentPlayerId();
            string conversationId = GetConversationId(currentUserId, friendId);
            
            if (privateChatHistory.ContainsKey(conversationId))
            {
                privateChatHistory[conversationId].Clear();
                OnPrivateChatHistoryUpdated?.Invoke(conversationId, privateChatHistory[conversationId]);
            }
        }
        
        /// <summary>
        /// 获取当前玩家ID
        /// </summary>
        private string GetCurrentPlayerId()
        {
            // TODO: 实现获取当前玩家ID的逻辑
            return "player_001";
        }
        
        /// <summary>
        /// 获取当前玩家名称
        /// </summary>
        private string GetCurrentPlayerName()
        {
            // TODO: 实现获取当前玩家名称的逻辑
            return "CurrentPlayer";
        }
        
        /// <summary>
        /// 接收来自网络的消息
        /// </summary>
        /// <param name="message">消息数据</param>
        public void ReceiveNetworkMessage(MessageData message)
        {
            if (message.isPrivate && !string.IsNullOrEmpty(message.recipientId))
            {
                // 处理私聊消息
                AddPrivateMessageToHistory(message.senderId, message.recipientId, message);
            }
            else
            {
                // 处理公共消息
                ChatChannel channel = message.content.Contains("[Room]") ? ChatChannel.Room : ChatChannel.Global;
                AddMessageToHistory(channel, message);
            }
            
            // 触发消息接收事件
            OnMessageReceived?.Invoke(message);
        }
    }
}