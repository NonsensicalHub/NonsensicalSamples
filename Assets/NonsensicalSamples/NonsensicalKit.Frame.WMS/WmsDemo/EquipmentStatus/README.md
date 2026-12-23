# EquipmentStatus

WmsDemo 的设备管理面板胶水：在线状态缓存 / 采集 / 格式化（AGV、堆垛、提升）。

源在 `frame.wms` 的 `Samples~/WmsDemo/EquipmentStatus`，导入后在本目录。`frame.wms` 本体不依赖海康；本程序集用 versionDefines，只有工程里有 `frame.hikvision` 才编译。无海康包时本集跳过，面板走 WMS Mock。
