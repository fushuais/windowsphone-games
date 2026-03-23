# windowsphone-games 项目说明

## 项目概览
本项目是一个 Unity 移动端 UI/小游戏演示工程，整体视觉风格参考 Windows Phone（Metro）。

核心包含：
- 主页磁贴（Turnstile 风格切换）
- 设置页面（主题/强调色）
- 卡牌包模块（九宫格、纵向滚动、详情横向浏览）
- 小游戏：连连看、消灭星星
- 卡牌预览：点击或长按放大查看

## 目录结构
- `Assets/Scripts/CardGame/UI/HomepageTurnstileMenu.cs`：主页与功能主入口
- `Assets/Resources/CardCovers`：本地卡牌封面素材目录（默认不纳入 Git）
- `scripts/unity-compile-check.sh`：批处理编译检查脚本

## 运行方式
1. 使用 Unity 6000.4.0f1 打开项目
2. 打开 `Assets/Scenes/GameScene.unity`
3. 进入 Play 模式体验主页与小游戏

## 资源管理策略
为控制仓库体积，以下资源默认不推送：
- `Assets/Resources/CardCovers/**`
- `Assets/Graphics/Audios/**/*.flac`

如需本地体验完整卡牌包，请自行放入：
- `Assets/Resources/CardCovers`

## 当前特性
- 主页磁贴转场与应用页转场
- 卡牌包分页懒加载（九宫格）
- 详情图横向分页懒加载
- 缩略图缓存（限制上限，避免内存膨胀）

