using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace Game.Core
{
    /// <summary>
    /// 游戏管理器类，负责游戏状态管理、场景切换和核心游戏逻辑控制
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        public enum GameState
        {
            MainMenu,
            Lobby,
            Loading,
            Playing,
            Paused,
            GameOver,
            Victory
        }
        
        [SerializeField] private GameState currentState = GameState.MainMenu;
        [SerializeField] private float respawnTime = 3f;
        
        public event Action<GameState> OnGameStateChanged;
        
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
            InitializeGame();
        }
        
        /// <summary>
        /// 初始化游戏
        /// </summary>
        private void InitializeGame()
        {
            // 注册场景加载完成事件
            SceneManager.sceneLoaded += OnSceneLoaded;
            
            // 初始化游戏状态
            ChangeGameState(GameState.MainMenu);
        }
        
        /// <summary>
        /// 场景加载完成事件
        /// </summary>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"Scene loaded: {scene.name}");
            
            // 根据场景名称设置游戏状态
            switch (scene.name)
            {
                case "MainMenu":
                    ChangeGameState(GameState.MainMenu);
                    break;
                case "Lobby":
                    ChangeGameState(GameState.Lobby);
                    break;
                case "Game":
                    ChangeGameState(GameState.Playing);
                    break;
                default:
                    ChangeGameState(GameState.Loading);
                    break;
            }
        }
        
        /// <summary>
        /// 改变游戏状态
        /// </summary>
        /// <param name="newState">新的游戏状态</param>
        public void ChangeGameState(GameState newState)
        {
            if (currentState == newState)
            {
                return;
            }
            
            GameState previousState = currentState;
            currentState = newState;
            
            Debug.Log($"Game state changed from {previousState} to {currentState}");
            
            // 触发游戏状态改变事件
            OnGameStateChanged?.Invoke(currentState);
            
            // 根据新状态执行相应操作
            HandleGameStateChange(newState);
        }
        
        /// <summary>
        /// 处理游戏状态改变
        /// </summary>
        /// <param name="newState">新的游戏状态</param>
        private void HandleGameStateChange(GameState newState)
        {
            switch (newState)
            {
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    break;
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 1f;
                    // TODO: 显示游戏结束界面
                    break;
                case GameState.Victory:
                    Time.timeScale = 1f;
                    // TODO: 显示胜利界面
                    break;
            }
        }
        
        /// <summary>
        /// 加载场景
        /// </summary>
        /// <param name="sceneName">场景名称</param>
        public void LoadScene(string sceneName)
        {
            ChangeGameState(GameState.Loading);
            SceneManager.LoadScene(sceneName);
        }
        
        /// <summary>
        /// 重新加载当前场景
        /// </summary>
        public void ReloadScene()
        {
            ChangeGameState(GameState.Loading);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        /// <summary>
        /// 退出游戏
        /// </summary>
        public void QuitGame()
        {
            Debug.Log("Quitting game...");
            
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        
        /// <summary>
        /// 处理玩家死亡
        /// </summary>
        /// <param name="player">死亡的玩家</param>
        public void HandlePlayerDeath(GameObject player)
        {
            Debug.Log($"Player died: {player.name}");
            
            // TODO: 实现玩家重生逻辑
            // Invoke(nameof(RespawnPlayer), respawnTime);
        }
        
        /// <summary>
        /// 玩家重生
        /// </summary>
        private void RespawnPlayer()
        {
            // TODO: 实现玩家重生逻辑
        }
        
        /// <summary>
        /// 获取当前游戏状态
        /// </summary>
        /// <returns>当前游戏状态</returns>
        public GameState GetCurrentState()
        {
            return currentState;
        }
        
        /// <summary>
        /// 检查当前游戏是否在运行中
        /// </summary>
        /// <returns>游戏是否在运行中</returns>
        public bool IsGameRunning()
        {
            return currentState == GameState.Playing;
        }
        
        /// <summary>
        /// 暂停游戏
        /// </summary>
        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                ChangeGameState(GameState.Paused);
            }
        }
        
        /// <summary>
        /// 继续游戏
        /// </summary>
        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                ChangeGameState(GameState.Playing);
            }
        }
        
        /// <summary>
        /// 切换暂停状态
        /// </summary>
        public void TogglePause()
        {
            if (currentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (currentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
        
        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}