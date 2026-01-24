# 多人在线移动端游戏

## 项目概述

一款基于Unity开发的2D多人射击游戏，支持实时多人对战、房间创建、玩家匹配和社交功能。该项目针对独立开发者设计，采用Photon Fusion实现稳定的多人在线功能，集成Firebase进行数据存储，支持Android和iOS平台。

## 核心功能

### 游戏玩法
- 2D射击游戏，支持角色移动、射击、生命值系统
- 多种游戏模式：1v1、2v2
- 积分系统和战绩统计

### 多人在线功能
- 房间创建与管理
- 玩家匹配系统
- 实时数据同步
- 低延迟多人对战

### 社交功能
- 好友添加与管理
- 游戏邀请
- 实时聊天

## 技术栈

### 客户端
- **游戏引擎**：Unity 2022.3 LTS
- **编程语言**：C#
- **多人框架**：Photon Fusion
- **数据存储**：Firebase Realtime Database
- **版本控制**：Git + GitHub

### 服务器
- **实时游戏服务器**：Photon Cloud
- **数据存储**：Firebase
- **CI/CD**：GitHub Actions

## 项目结构

```
├── Assets/                  # Unity项目资源
│   ├── Scripts/            # C#脚本
│   │   ├── Core/           # 核心游戏逻辑
│   │   ├── Multiplayer/     # 多人在线功能
│   │   ├── UI/             # 用户界面
│   │   └── Utils/          # 工具类
│   ├── Scenes/             # 游戏场景
│   ├── Prefabs/            # 预制体
│   ├── Resources/          # 资源文件
│   └── Plugins/            # 第三方插件
├── Packages/              # Unity Package Manager
├── ProjectSettings/       # 项目设置
├── ci/                    # CI配置
├── docs/                  # 技术文档
├── README.md              # 项目说明
└── .gitignore             # Git忽略文件
```

## 开发环境设置

### 系统要求
- **操作系统**：Windows 10/11或macOS
- **Unity版本**：2022.3 LTS
- **IDE**：Visual Studio 2022 Community
- **Java Development Kit**：JDK 11
- **Android SDK**：Android Studio 2022.3.1+
- **Xcode**：15.0+ (仅iOS开发)

### 安装步骤

1. **克隆仓库**
   ```bash
   git clone https://github.com/yourusername/multiplayer-mobile-game.git
   cd multiplayer-mobile-game
   ```

2. **打开项目**
   - 使用Unity Hub添加并打开项目
   - Unity会自动导入依赖包

3. **配置第三方服务**
   - **Photon Fusion**：
     - 登录[Photon Dashboard](https://dashboard.photonengine.com/)
     - 创建应用，获取App ID
     - 在Unity编辑器中打开`Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings`
     - 填入App ID
   - **Firebase**：
     - 登录[Firebase Console](https://console.firebase.google.com/)
     - 创建项目，添加Android/iOS应用
     - 下载配置文件(`google-services.json`和`GoogleService-Info.plist`)
     - 分别放置到`Assets/Plugins/Android`和`Assets/Plugins/iOS`目录

4. **构建项目**
   - Android：
     - 选择`File > Build Settings > Android > Switch Platform`
     - 点击`Build and Run`
   - iOS：
     - 选择`File > Build Settings > iOS > Switch Platform`
     - 点击`Build`
     - 在Xcode中打开生成的项目，配置签名，然后构建到设备

## 自动化构建

### GitHub Actions配置

项目已配置GitHub Actions，支持自动构建Android APK和iOS IPA文件。

#### 触发条件
- 主分支代码提交
- 发布标签

#### 构建流程
1. 拉取代码
2. 安装Unity编辑器
3. 构建Android APK
4. 构建iOS IPA
5. 上传构建产物

### 手动触发构建

```bash
# 推送标签触发构建
git tag v1.0.0
git push origin v1.0.0
```

## 开发文档

### 核心模块说明

1. **游戏核心**
   - 角色控制：`Assets/Scripts/Core/PlayerController.cs`
   - 射击系统：`Assets/Scripts/Core/ShootingSystem.cs`
   - 碰撞检测：`Assets/Scripts/Core/CollisionManager.cs`

2. **多人在线**
   - 房间管理：`Assets/Scripts/Multiplayer/RoomManager.cs`
   - 玩家匹配：`Assets/Scripts/Multiplayer/MatchmakingSystem.cs`
   - 数据同步：`Assets/Scripts/Multiplayer/NetworkManager.cs`

3. **UI系统**
   - 主菜单：`Assets/Scripts/UI/MainMenu.cs`
   - 游戏界面：`Assets/Scripts/UI/GameUI.cs`
   - 结算界面：`Assets/Scripts/UI/Scoreboard.cs`

4. **社交功能**
   - 好友系统：`Assets/Scripts/Social/FriendManager.cs`
   - 聊天系统：`Assets/Scripts/Social/ChatSystem.cs`

### 开发规范

1. **命名规范**
   - 类名：PascalCase
   - 方法名：PascalCase
   - 变量名：camelCase
   - 常量：ALL_CAPS_WITH_UNDERSCORES

2. **代码结构**
   - 每个脚本职责单一
   - 遵循MVC设计模式
   - 使用事件系统解耦

3. **版本控制**
   - 提交信息清晰，遵循Conventional Commits
   - 功能开发使用feature分支
   - 定期合并到主分支

## 测试与调试

### 本地测试

1. **Unity编辑器测试**
   - 使用Photon Fusion的本地模拟模式
   - 同时运行多个Unity实例进行测试

2. **真机测试**
   - 构建到Android/iOS设备
   - 使用Photon Cloud进行真实网络测试

### 调试工具

- **Unity Console**：查看日志信息
- **Photon Dashboard**：监控房间和玩家状态
- **Firebase Console**：查看数据变化

## 部署与发布

### 应用商店发布

1. **Android**
   - 生成AAB文件
   - 上传到Google Play Console
   - 配置应用信息，提交审核

2. **iOS**
   - 生成IPA文件
   - 上传到App Store Connect
   - 配置应用信息，提交审核

### 服务器部署

- Photon Fusion和Firebase均为托管服务，无需自行部署服务器
- 定期监控服务器状态和性能

## 后续维护

### 常见问题排查

1. **多人连接问题**
   - 检查Photon App ID是否正确
   - 确认网络连接正常
   - 查看Photon Dashboard的实时日志

2. **数据同步延迟**
   - 优化网络代码，减少数据传输量
   - 使用预测和插值技术
   - 调整Photon Fusion的网络参数

3. **性能问题**
   - 优化资源，减少Draw Calls
   - 使用对象池减少GC
   - 调整LOD和纹理压缩

### 功能扩展建议

1. **游戏内容**
   - 新增地图和角色
   - 开发新的游戏模式
   - 添加道具系统

2. **社交功能**
   - 公会系统
   - 排行榜
   - 语音聊天

3. **商业化**
   - 广告集成
   - 内购系统
   - 皮肤商城

## 许可证

MIT License

## 联系方式

- 开发者：[Your Name]
- Email：[your.email@example.com]
- GitHub：[https://github.com/yourusername]

## 更新日志

### v1.0.0 (2026-01-24)
- 初始版本发布
- 实现核心游戏玩法
- 完成多人在线功能
- 支持Android和iOS平台
- 配置GitHub Actions自动构建

---

**项目遵循MVP原则，优先实现核心功能，后续将持续更新和优化。**