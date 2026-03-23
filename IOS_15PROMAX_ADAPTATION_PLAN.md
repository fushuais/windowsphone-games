# iPhone 15 Pro Max (iOS 15+) Adaptation Plan

更新时间：2026-03-23

## 1. 设定最低 iOS 版本为 15.0（已执行）
- 目标：对齐你的目标机型和系统基线，减少低版本兼容成本。
- 执行：`ProjectSettings/ProjectSettings.asset` -> `iOSTargetOSVersionString: 15.0`

## 2. 配置 iOS 包名与版本号（已执行）
- 目标：保证 Xcode/ASC 识别到有效 iOS 标识。
- 执行：
  - `applicationIdentifier.iPhone: com.DefaultCompany.CardDemo`
  - `buildNumber.iPhone: 1`

## 3. 开启 Apple 自动签名（已执行）
- 目标：降低本地证书配置复杂度。
- 执行：`appleEnableAutomaticSigning: 1`

## 4. 启用 ProMotion（已执行）
- 目标：支持 iPhone 15 Pro Max 高刷。
- 执行：`appleEnableProMotion: 1`

## 5. 旋转策略收敛（已执行）
- 目标：减少倒置方向导致的 UI 适配问题。
- 执行：`allowedAutorotateToPortraitUpsideDown: 0`

## 6. 增加隐私文案占位（已执行）
- 目标：避免未来接入权限能力时因空文案被拒审。
- 执行：填充 `cameraUsageDescription/locationUsageDescription/microphoneUsageDescription`

## 7. 全局 Safe Area 适配（已执行）
- 目标：解决刘海/灵动岛/底部手势区遮挡。
- 执行：新增脚本
  - `Assets/Scripts/CardGame/UI/SafeAreaAdapter.cs`
  - `Assets/Scripts/CardGame/UI/IOSRuntimeAdaptationBootstrap.cs`
  - 主页运行时 `HomeCanvas` 自动挂 `SafeAreaAdapter`

## 8. 帧率策略统一（已执行）
- 目标：避免 iOS 端帧率不稳定。
- 执行：运行时设置
  - `QualitySettings.vSyncCount = 0`
  - `Application.targetFrameRate = 120/60`（按屏幕刷新率判断）

## 9. iOS 图标与启动图完善（待执行，需素材）
- 目标：满足发布要求和视觉一致性。
- 待执行：在 Unity Player Settings 中补齐 iPhone/iPad icon 与 Launch Screen 资源。

## 10. 真机验证矩阵（待执行，需你在 Xcode/真机完成）
- 目标：验证适配质量。
- 待执行清单：
  1) iPhone 15 Pro Max（竖屏/横屏切换）
  2) Safe Area：顶部/底部无遮挡
  3) 前后台切换、来电中断恢复
  4) 60/120Hz 帧率表现
  5) 构建归档与 TestFlight 安装
