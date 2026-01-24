using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Game.Multiplayer;
using Game.Core;

namespace Game.UI
{
    /// <summary>
    /// 主菜单类，负责主菜单的显示和交互
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button multiplayerButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Toggle fullscreenToggle;
        
        private void Start()
        {
            InitializeMenu();
            LoadSettings();
        }
        
        /// <summary>
        /// 初始化菜单
        /// </summary>
        private void InitializeMenu()
        {
            // 添加按钮事件监听器
            if (playButton != null)
            {
                playButton.onClick.AddListener(StartSinglePlayerGame);
            }
            
            if (multiplayerButton != null)
            {
                multiplayerButton.onClick.AddListener(StartMultiplayerGame);
            }
            
            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(ToggleSettingsPanel);
            }
            
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
            
            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }
            
            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            }
            
            // 隐藏设置面板
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }
        
        /// <summary>
        /// 开始单人游戏
        /// </summary>
        private void StartSinglePlayerGame()
        {
            Debug.Log("Starting single player game...");
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeGameState(GameManager.GameState.Playing);
                GameManager.Instance.LoadScene("Game");
            }
            else
            {
                SceneManager.LoadScene("Game");
            }
        }
        
        /// <summary>
        /// 开始多人游戏
        /// </summary>
        private void StartMultiplayerGame()
        {
            Debug.Log("Starting multiplayer game...");
            
            // 初始化网络管理器
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.Initialize();
                NetworkManager.Instance.ConnectToServer();
            }
            
            // 加载游戏场景
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeGameState(GameManager.GameState.Loading);
            }
            SceneManager.LoadScene("Lobby");
        }
        
        /// <summary>
        /// 切换设置面板显示
        /// </summary>
        private void ToggleSettingsPanel()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(!settingsPanel.activeSelf);
            }
        }
        
        /// <summary>
        /// 退出游戏
        /// </summary>
        private void QuitGame()
        {
            Debug.Log("Quitting game...");
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.QuitGame();
            }
            else
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }
        
        /// <summary>
        /// 加载设置
        /// </summary>
        private void LoadSettings()
        {
            // 加载音量设置
            if (volumeSlider != null)
            {
                volumeSlider.value = PlayerPrefs.GetFloat("Volume", 0.7f);
            }
            
            // 加载全屏设置
            if (fullscreenToggle != null)
            {
                fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            }
        }
        
        /// <summary>
        /// 音量变化事件
        /// </summary>
        private void OnVolumeChanged(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("Volume", value);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// 全屏变化事件
        /// </summary>
        private void OnFullscreenChanged(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
            PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// 关闭设置面板
        /// </summary>
        public void CloseSettingsPanel()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }
    }
}