using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using System;

namespace Game.UI
{
    /// <summary>
    /// 游戏界面类，负责游戏中的用户界面，包括生命值显示、分数显示、暂停菜单等
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Text healthText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text playerCountText;
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text finalScoreText;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button quitToMenuButton;
        
        private HealthSystem playerHealthSystem;
        private bool isPaused = false;
        
        private void Start()
        {
            InitializeUI();
            RegisterEventListeners();
        }
        
        private void OnDestroy()
        {
            UnregisterEventListeners();
        }
        
        /// <summary>
        /// 初始化UI元素
        /// </summary>
        private void InitializeUI()
        {
            // 隐藏暂停菜单和游戏结束面板
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(false);
            }
            
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
            
            // 添加按钮事件监听器
            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(TogglePauseMenu);
            }
            
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(ResumeGame);
            }
            
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(RestartGame);
            }
            
            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(ReturnToMainMenu);
            }
            
            if (playAgainButton != null)
            {
                playAgainButton.onClick.AddListener(PlayAgain);
            }
            
            if (quitToMenuButton != null)
            {
                quitToMenuButton.onClick.AddListener(QuitToMenu);
            }
        }
        
        /// <summary>
        /// 注册事件监听器
        /// </summary>
        private void RegisterEventListeners()
        {
            // 注册游戏状态变化事件
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
            }
            
            // 查找玩家并注册生命值变化事件
            FindPlayerHealthSystem();
        }
        
        /// <summary>
        /// 取消注册事件监听器
        /// </summary>
        private void UnregisterEventListeners()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
            }
            
            if (playerHealthSystem != null)
            {
                playerHealthSystem.OnHealthChanged -= UpdateHealthUI;
                playerHealthSystem.OnDeath -= ShowGameOverPanel;
            }
        }
        
        /// <summary>
        /// 查找玩家生命值系统
        /// </summary>
        private void FindPlayerHealthSystem()
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                playerHealthSystem = player.GetComponent<HealthSystem>();
                
                if (playerHealthSystem != null)
                {
                    playerHealthSystem.OnHealthChanged += UpdateHealthUI;
                    playerHealthSystem.OnDeath += ShowGameOverPanel;
                    
                    // 初始化生命值UI
                    UpdateHealthUI(playerHealthSystem.GetCurrentHealth(), playerHealthSystem.GetMaxHealth());
                }
            }
        }
        
        /// <summary>
        /// 游戏状态变化事件
        /// </summary>
        private void OnGameStateChanged(GameManager.GameState newState)
        {
            switch (newState)
            {
                case GameManager.GameState.Playing:
                    ResumeGame();
                    break;
                case GameManager.GameState.Paused:
                    ShowPauseMenu();
                    break;
                case GameManager.GameState.GameOver:
                    ShowGameOverPanel();
                    break;
            }
        }
        
        /// <summary>
        /// 更新生命值UI
        /// </summary>
        private void UpdateHealthUI(int currentHealth, int maxHealth)
        {
            if (healthSlider != null)
            {
                healthSlider.maxValue = maxHealth;
                healthSlider.value = currentHealth;
            }
            
            if (healthText != null)
            {
                healthText.text = $"Health: {currentHealth}/{maxHealth}";
            }
        }
        
        /// <summary>
        /// 更新分数UI
        /// </summary>
        public void UpdateScoreUI(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }
        }
        
        /// <summary>
        /// 更新玩家数量UI
        /// </summary>
        public void UpdatePlayerCountUI(int playerCount)
        {
            if (playerCountText != null)
            {
                playerCountText.text = $"Players: {playerCount}";
            }
        }
        
        /// <summary>
        /// 切换暂停菜单
        /// </summary>
        private void TogglePauseMenu()
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                ShowPauseMenu();
            }
        }
        
        /// <summary>
        /// 显示暂停菜单
        /// </summary>
        private void ShowPauseMenu()
        {
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(true);
            }
            
            isPaused = true;
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }
            
            Time.timeScale = 0f;
        }
        
        /// <summary>
        /// 恢复游戏
        /// </summary>
        private void ResumeGame()
        {
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(false);
            }
            
            isPaused = false;
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
            
            Time.timeScale = 1f;
        }
        
        /// <summary>
        /// 重新开始游戏
        /// </summary>
        private void RestartGame()
        {
            ResumeGame();
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReloadScene();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
        }
        
        /// <summary>
        /// 返回主菜单
        /// </summary>
        private void ReturnToMainMenu()
        {
            ResumeGame();
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeGameState(GameManager.GameState.MainMenu);
                GameManager.Instance.LoadScene("MainMenu");
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            }
        }
        
        /// <summary>
        /// 显示游戏结束面板
        /// </summary>
        private void ShowGameOverPanel()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeGameState(GameManager.GameState.GameOver);
            }
            
            // 更新最终分数
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {scoreText.text.Split(':')[1].Trim()}";
            }
            
            Time.timeScale = 0f;
        }
        
        /// <summary>
        /// 再玩一次
        /// </summary>
        private void PlayAgain()
        {
            RestartGame();
        }
        
        /// <summary>
        /// 退出到主菜单
        /// </summary>
        private void QuitToMenu()
        {
            ReturnToMainMenu();
        }
        
        /// <summary>
        /// 处理输入
        /// </summary>
        private void Update()
        {
            // ESC键或暂停按钮处理
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePauseMenu();
            }
        }
    }
}