# Frame Sample Scenes

## FrameWindowExample.unity

最小 Window 演示（不接 MQTT）。窗口壳预制体在 `frame.wms` 的 WmsDemo 示例里，需要先导入那个示例。

场景文件：`Samples~/Frame Sample/Scenes/FrameWindowExample.unity`。Package Manager 导入后在 `Assets/Samples/.../Frame Sample/Scenes/`。

### 怎么用

1. 导入 `frame.wms` 的 **WmsDemo**，再打开上面的场景
2. Play
3. 点击屏幕中央按钮 **「打开角色详情」**
4. 弹出带标题栏的窗口；点关闭按钮关掉

### 场景里有什么

| 对象 | 作用 |
|------|------|
| Main Camera | 纯色背景相机 |
| FrameWindowExampleBootstrap | 运行时创建 Canvas、EventSystem、`WindowContainerManager`、按钮与内容模板 |

窗口壳：`Resources.Load("设备管理/Window/Window")`  
→ 预制体在 `frame.wms` 的 `Samples~/WmsDemo/Resources/设备管理/Window/Window.prefab`。导入 WmsDemo 后，这个 Resources 目录才会进工程。

### 不需要

- 不需要 `Resources/Services`（MQTT / DigitalTwinUIManager）
- 不需要 AGV / Highlight 适配器。海康对接在可选包 `frame.hikvision`，不在本示例里

### 若打不开窗

- Console 报 Resources.Load 失败：确认已导入 `frame.wms` 的 WmsDemo，且 `Resources/设备管理/Window/Window.prefab` 在工程里
- 报未找到 `WindowContainerManager`：看 Bootstrap 是否启用、IOCC 是否被其它系统清掉
- TMP 字体粉块：工程需有 TextMesh Pro 默认/中文字体（本工程有 TextMesh Pro Chinese）

### 可选：Editor 再生成一版带预制体引用的场景

菜单 **Tools / NonsensicalKit / Frame / 编辑 / 生成窗口示例场景**。该脚本仍把场景和内容预制体写到 `Assets/FrameSample/`，并到 `Assets/FrameSample/WmsDemo/...` 找窗口壳，和当前示例位置不一致。
