# 海康对接（本工程）

本目录是 NonsensicalSamples 自己的海康 AGV 对接，路径 `Assets/Hikvision`。不在任何 NonsensicalKit UPM 包里，也不在包的示例里。导入这些包不会带上本目录。

内容是站点配置与 HTTP 请求、AGV 孪生与路径采样、设备状态聚合、编辑器导入与联调窗口。

## 目录

| 程序集 | 目录 |
| --- | --- |
| `Frame.BizKit.WMS.Hikvision` | `Hikvision/`（站点配置、网络请求） |
| `Frame.BizKit.WMS.EquipmentStatus` | `EquipmentStatus/`（设备状态采集与格式化） |
| `HikvisionAgv.Runtime` | `HikvisionAgv/Runtime/` |
| `HikvisionAgv.Editor` | `HikvisionAgv/Editor/` |
