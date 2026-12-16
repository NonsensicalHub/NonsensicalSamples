# ThirdParty（随 Frame Sample，非 Frame API）

本目录不再附带 XCharts。插件和图表绑定在宿主工程 `Assets/ThirdParty/XCharts`（`XCharts.Runtime` / `XCharts.Editor`，绑定程序集 `Frame.Core.XCharts`）。

## ZCalendar 已迁出 Sample
日历组件在包本体 **`Frame/ThirdParty/ZCalendar`**（程序集 `ZCalendar`），随包加载，**不再**随 Frame Sample 拷贝。

原因：Sample 内父预制体（`高效盘点` / `SearchTool`）嵌套引用 `Zcalendar.prefab`（GUID `22bc9fe…`）。若该 prefab 也在 Sample 里，整包 Import 时父资源可能在子 GUID 尚未按 meta 登记前就导入，Editor 会报 `Missing Prefab with guid: 22bc9fe…`（日志里甚至出现过同一路径被临时登记成其它 GUID）。放到包本体后 GUID 常驻，Import Sample 只导入引用方，嵌套可解析。

## 使用方式
1. ZCalendar / `SearchTool`：直接用包内 `Frame/ThirdParty/ZCalendar` + `Frame/BizKit/WMS/Scripts/Optional/ZCalendar`
2. 图表：宿主工程 `Assets/ThirdParty/XCharts`
