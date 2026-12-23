> 本目录为 UPM Sample（`Samples~/Frame Sample`）。需在 Package Manager 中 Import **Frame Sample** 后才会复制到工程 `Assets/Samples/...`。

# Frame Sample — Frame 示例

本目录是 **Frame 的示例**，与 `Frame/`（框架本体）分离，不进入 `Frame.Core` 的硬依赖。海康对接在可选包 `frame.hikvision`，不在本示例里。

| 子目录 | 内容 |
|--------|------|
| `ThirdParty/` | 不附带 XCharts，也不附带 ZCalendar。日历在 `frame.wms` 包的 `ThirdParty/ZCalendar` |
| `Adapters/HighlightPlus/` | 向 `FocusPointManager.HighlightHandler` 注入 HighlightPlus 实现 |
| `WindowExamples/` | 通用 Window 演示（非 WMS） |
| `Scenes/` | `FrameWindowExample.unity` |
| `Editor/`、`Tools/`、`Video/` | 示例编辑器、工具与视频资源 |

## 与宿主 Services 的分工

- **DigitalTwinUIManager / MQTTManager** 等：由**宿主项目**放在 `Resources/Services/`，Frame 代码通过 `ServicePrefab("Services/...")` 加载。
- **注视相机**：在场景 `FocusPointManager` 上配置 `m_focusCameraPrefab`。示例预制体在 `frame.wms` 示例 `Samples~/WmsDemo/Resources/注视相机.prefab`。

## 录制回放

预制体在 `frame.wms` 示例 `Samples~/WmsDemo/Prefabs/RecordPlaybackControl.prefab`。

## 业务可选程序集提醒

- WMS `SearchTool` 在 `frame.wms` 的 `Frame.BizKit.WMS.ZCalendar`，日历在该包 `ThirdParty/ZCalendar`。
- 图表在宿主工程 `Assets/ThirdParty/XCharts`（插件 `XCharts.Runtime`，绑定 `Frame.Core.XCharts`），不在本示例里。
