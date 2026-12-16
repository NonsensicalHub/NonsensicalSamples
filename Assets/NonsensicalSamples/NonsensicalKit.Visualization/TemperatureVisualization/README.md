# Temperature Visualization Sample

温度场可视化演示：离散传感器 → IDW 插值 → 体积云图 / 切片 / 等温面。

核心库仍在包内 `Packages/com.nonsensicallab.nonsensicalkit.simulation/TemperatureVisualization/`。本目录只包含演示场景与 Demo 脚本。

## 使用

1. 打开 `温度可视化.unity`。
2. 选中场景中的 `TemperatureVisualization` 物体，在 `TemperatureVisualizationDemoSetup` 上按需使用 Inspector 按钮生成核心组件和 Demo UI。
3. 进入 Play：右键拖动旋转视角，滚轮缩放；切片位置用 UI 滑块调节。
4. 默认模式为 Volume（整个立方体云图），切片默认关闭。

详细配置见包内 `TemperatureVisualization/Docs/SetupGuide.md`。
