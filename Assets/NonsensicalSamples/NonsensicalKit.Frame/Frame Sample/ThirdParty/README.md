# ThirdParty（随 Frame Sample，非 Frame API）

本目录不附带插件。

## XCharts

插件和图表绑定在宿主工程 `Assets/ThirdParty/XCharts`（`XCharts.Runtime` / `XCharts.Editor`，绑定程序集 `Frame.Core.XCharts`）。

## ZCalendar

日历在 `com.nonsensicallab.nonsensicalkit.frame.wms` 的 `ThirdParty/ZCalendar`（程序集 `ZCalendar`），不在 Frame 包，也不随 Frame Sample 拷贝。`SearchTool` 在该包 `WMS/Scripts/Optional/ZCalendar/`。

日历不放在 Frame Sample 里：Sample 内父预制体（`高效盘点` / `SearchTool`）嵌套引用 `Zcalendar.prefab`（GUID `22bc9fe…`）。若该 prefab 也在 Sample 里，整包 Import 时父资源可能在子 GUID 尚未按 meta 登记前就导入，Editor 会报 `Missing Prefab with guid: 22bc9fe…`。放到 `frame.wms` 包后 GUID 随该包常驻，Import Sample 只导入引用方。
