# NonsensicalKit.VisualMotion 示例

工业孪生「高级感」交互表现可视化示例。用简单几何体模拟产线设备，不依赖项目美术资源。示例拆成多个场景：

| 场景 | 看什么 |
| --- | --- |
| `PresentationDemo.unity` | 镜头过渡、聚焦、待机环绕、状态提示 |
| `UiMotionDemo.unity` | 界面动效与主题：面板出入场、列表错开出现、弹窗缩放、数字滚动、进度填充、状态色过渡、主题切换、按钮悬停反馈 |
| `WallSeeThroughDemo.unity` | 墙面透视：靠近墙体时墙面变透明，可开关透视对比 |
| `LabelsDemo.unity` | 标注引线、标签避让、遮挡/距离淡出 |
| `SelectAlertDemo.unity` | 悬停预选、选中落点环、告警定位 |
| `CutAvoidDemo.unity` | 剖切查看、镜头避障 |
| `PathFlowDemo.unity` | 路径流向 |
| `OffscreenIndicatorDemo.unity` | 画外指示：画面外的告警/选中设备在屏幕边缘显示箭头，点箭头转向 |
| `IntroRevealDemo.unity` | 开场依次出现：地面、厂房、设备按顺序淡入升起，可重新播放 |
| `CameraTourDemo.unity` | 自动巡航：预设视角依次过渡并停留，操作镜头即停 |
| `FloorExplodeDemo.unity` | 楼层分离：抬起或移开上层露出下面一层，可合拢 |

## 怎么用

1. 打开上表中的场景（开发工程：`Assets/NonsensicalSamples/NonsensicalKit.VisualMotion`）。
2. 进入 Play。
3. 多数场景用左侧中文按钮操作。`SelectAlertDemo` 主要靠鼠标：悬停看预选，左键点击选中设备。转动镜头按各场景说明拖动；`SelectAlertDemo` 用右键拖动，因为左键用来点选。每个场景的说明文字会告诉你看哪里。

场景内容由对应 `*Bootstrap` 在运行时搭建；重新进入 Play 即可重置。

## 注意

- 需要 EventSystem 才能点 UI；引导脚本会在缺失时自动创建。
- 中文 UI 使用 `Resources.Load<TMP_FontAsset>("Fonts & Materials/SourceHanSansSC-Normal-2 SDF")`。
- CanvasScaler：ScaleWithScreenSize，参考分辨率 1920×1080，match 0.5。
