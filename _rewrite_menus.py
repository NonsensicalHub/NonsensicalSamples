# -*- coding: utf-8 -*-
"""Rewrite NonsensicalKit editor menu paths. Not part of the product."""
import os
import re

root = r"C:\Users\24794\Desktop\Workspace\Unity\01_Tony\NonsensicalKit"
skip_parts = (
    "NaughtyAttributes",
    "ThirdParty",
    "Plugins",
    "XCharts",
    "WebGLSupport",
    "LoopScrollRect-master",
)
skip_path_bits = (
    os.path.join("Assets", "TextMesh Pro"),
    os.path.join("Assets", "ThirdParty"),
    os.path.join("Assets", "Plugins"),
)
phrases = {
    "Package Manager": "包管理器",
    "GUIStyleViewer": "GUI 样式查看器",
    "AssestBundle辅助工具": "AssetBundle 辅助工具",
    "批量添加MeshCollider": "批量添加 MeshCollider",
    "Prefs修改器": "偏好设置修改器",
    "Init NonsensicalSetting|初始化配置文件": "初始化配置文件",
    "Updater": "更新器",
    "Anchor Editor": "锚点编辑器",
    "Settings": "设置",
    "Open DAG Editor": "打开 DAG 编辑器",
    "CreateConfigObject": "创建配置对象",
    "CreateListTable": "创建列表表格",
    "ScrollTable": "滚动表格 (ScrollTable)",
    "ScrollView": "滚动视图 (ScrollView)",
    "ScrollViewEx": "滚动视图扩展 (ScrollViewEx)",
    "ScrollView_MK2": "滚动视图 MK2 (ScrollView_MK2)",
    "Component Copier": "组件复制",
    "Sync LibVLC Define": "同步 LibVLC 宏",
    "Git Package Importer": "Git 包导入",
    "JSON Binding Editor": "JSON 绑定编辑器",
    "Reverse Selected Clip": "反转选中片段",
    "Build Window Example Scene": "生成窗口示例场景",
    "Run Zone Kernel Self-Tests": "运行区域内核自测",
    "Run All Warehouse Sim Self-Tests": "运行全部仓储仿真自测",
    "Run Scenario JSON Self-Tests": "运行 Scenario JSON 自测",
    "Scenario From JSON…": "从 JSON 创建 Scenario…",
    "本项目示例覆盖到包里": "示例覆盖到包里",
    "Copy Samples to Package Samples~": "示例覆盖到包里",
    "导入海康AGV地图到路网": "导入海康 AGV 地图到路网",
    "Set All Config": "设置全部配置",
    "Load Json": "加载 JSON",
    "Create Json": "创建 JSON",
    "test": "测试",
    "ResetZeroState": "重置零位",
    "ResetRobotState": "重置机械臂",
    "Cache Current As Original": "缓存当前为原始",
    "Expand Instant": "立即展开",
    "Collapse Instant": "立即折叠",
    "Expand": "展开",
    "Collapse": "折叠",
    "Toggle": "切换",
    "Fan Layout Group": "扇形布局 (FanLayoutGroup)",
    "UI World Line Connector": "世界连线 (UIWorldLineConnector)",
    "HighlightPlus Focus Highlight": "HighlightPlus 聚焦高亮",
    "SettingConfig": "设置配置 (SettingConfig)",
    "NonsensicalLogConfig": "日志配置 (NonsensicalLogConfig)",
    "PartConfigData": "部件配置 (PartConfigData)",
    "DAG": "DAG 图",
    "MqttClientConfig": "MQTT 客户端配置 (MqttClientConfig)",
    "SocketIOConfig": "SocketIO 配置 (SocketIOConfig)",
    "AlarmDetailsConfig": "告警详情 (AlarmDetailsConfig)",
    "DeviceIDConfig": "设备 ID 配置 (DeviceIDConfig)",
    "EquipmentImageConfig": "设备图片配置 (EquipmentImageConfig)",
    "LifterAlarmCategoryConfig": "提升机告警分类 (LifterAlarmCategoryConfig)",
    "RealTimeAlarmInfo": "实时告警 (RealTimeAlarmInfo)",
    "StackerAlarmCategoryConfig": "堆垛机告警分类 (StackerAlarmCategoryConfig)",
    "EquipmentElementIconConfig": "设备元素图标 (EquipmentElementIconConfig)",
    "HikvisionAgvSiteConfig": "海康 AGV 站点配置 (HikvisionAgvSiteConfig)",
    "TwinDataSourceConfig": "孪生数据源 (TwinDataSourceConfig)",
    "URLBaseConfig": "URL 基址 (URLBaseConfig)",
    "CameraControlConfig": "相机控制配置 (CameraControlConfig)",
    "SubScene Config": "子场景配置 (SubSceneConfig)",
    "DetailLabelConfig": "详情标签配置 (DetailLabelConfig)",
    "Scenario": "场景 (WarehouseSimScenario)",
    "Conveyor Map": "输送地图 (WarehouseConveyorMap)",
    "Strategy Profile": "策略配置 (WarehouseSimStrategyProfile)",
    "Bindings Asset": "绑定资产 (DefaultWarehouseSimulationBindingsAsset)",
    "CollectMissionData": "收集任务 (CollectMissionData)",
    "MissionData": "任务数据 (MissionData)",
    "ObjectMoveMissionData": "物体移动任务 (ObjectMoveMissionData)",
    "UnitData": "单元数据 (UnitData)",
    "ItemData": "物品数据 (ItemData)",
    "UIPositionConfig": "界面位置配置 (UIPositionConfig)",
    "IconInit": "图标初始配置 (IconInit)",
    "WebBridge": "网页桥 (WebBridge)",
    "FileSelector": "文件选择 (WebFileSelector)",
    "Iframe": "内嵌页 (WebIframe)",
    "InputDeviceSend": "输入设备发送 (WebInputDeviceSend)",
    "从 Scene 视角": "从场景视角",
    "海康/点位行为": "海康点位行为",
    "海康/点位映射": "海康点位映射",
}
drop_leading = {
    "Core", "Gameplay", "DigitalTwin", "UGUI", "WebGL", "Simulation", "CineShot",
    "ScriptAnimation", "WarehouseSimulation", "Frame", "Items", "Nonsensical", "UI",
    "ScriptableObjects", "ScriptableObject", "Cine", "FrameSample", "NonsensicalKit",
    "Config", "Framework", "Layout",
}
prefixes = (
    "Tools/NonsensicalKit/",
    "Tools/Vector Visualizer/",
    "Tools/Warehouse Simulation/",
    "Tools/仓储仿真/",
    "Tools/海康AGV/",
    "Tools/FrameSample/",
    "Tools/ScriptAnimation/",
    "Tools/DigitalTwin/",
    "Tools/Frame/",
    "Tools/Cine/",
    "Tools/",
    "Window/Warehouse Simulation/",
    "Window/",
    "GameObject/Nonsensical/UI/",
    "GameObject/Nonsensical/",
    "GameObject/",
    "Assets/Create/NonsensicalKit/UGUI/",
    "Assets/Create/NonsensicalKit/",
    "Assets/Create/Warehouse Simulation/",
    "Assets/Create/",
    "Assets/Warehouse Simulation/",
    "Assets/",
    "NonsensicalKit/ScriptableObject/",
    "NonsensicalKit/WebGL/",
    "Warehouse Simulation/",
    "ScriptAnimation/",
    "Frame Sample/",
    "海康AGV/",
    "ScriptableObjects/",
    "CineShot/",
    "DigitalTwin/",
    "Framework/",
    "Config/",
    "Layout/",
    "UI/",
)


def package_of(path):
    norm = path.replace("/", "\\")
    if any(bit in norm for bit in skip_path_bits):
        return None
    parts = set(norm.split("\\"))
    if parts & set(skip_parts):
        return None
    rules = (
        ("nonsensicalkit.core", "Core"),
        ("NonsensicalKit.Core", "Core"),
        ("nonsensicalkit.gameplay", "Gameplay"),
        ("NonsensicalKit.Gameplay", "Gameplay"),
        ("nonsensicalkit.digitaltwin", "DigitalTwin"),
        ("NonsensicalKit.DigitalTwin", "DigitalTwin"),
        ("nonsensicalkit.ugui", "UGUI"),
        ("NonsensicalKit.UGUI", "UGUI"),
        ("nonsensicalkit.webgl", "WebGL"),
        ("NonsensicalKit.WebGL", "WebGL"),
        ("nonsensicalkit.simulation", "Simulation"),
        ("NonsensicalKit.Simulation", "Simulation"),
        ("nonsensicalkit.cineshot", "CineShot"),
        ("NonsensicalKit.CineShot", "CineShot"),
        ("nonsensicalkit.scriptanimation", "ScriptAnimation"),
        ("NonsensicalKit.ScriptAnimation", "ScriptAnimation"),
        ("nonsensicalkit.warehousesimulation", "WarehouseSimulation"),
        ("NonsensicalKit.WarehouseSimulation", "WarehouseSimulation"),
        ("nonsensicalkit.frame", "Frame"),
        ("NonsensicalKit.Frame", "Frame"),
        (os.path.join("Assets", "Editor"), "Core"),
    )
    for needle, pkg in rules:
        if needle in path or needle in norm:
            return pkg
    return None


def split_shortcut(text):
    match = re.search(r" ([%#&_].+)$", text)
    if match:
        return text[: match.start()], match.group(1)
    return text, ""


def translate_segment(segment):
    return phrases.get(segment, segment)


def strip_prefix(text):
    for prefix in prefixes:
        if text.startswith(prefix):
            return text[len(prefix) :]
    return text


def translate_tail(tail):
    parts = [part for part in tail.split("/") if part]
    while parts and parts[0] in drop_leading:
        parts.pop(0)
    return "/".join(translate_segment(part) for part in parts)


def rewrite(kind, text, package):
    if text == "":
        return text
    if kind == "ContextMenu":
        return translate_segment(text.split("/")[-1])
    if kind == "PathNodeFeatureMenu":
        return phrases.get(text, text.split("/")[-1])
    if kind == "GenericMenu":
        return phrases.get(text, text)
    body, shortcut = split_shortcut(text)
    if kind == "MenuItem" and body.startswith("CONTEXT/"):
        parts = body.split("/")
        parts[-1] = translate_segment(parts[-1])
        return "/".join(parts) + shortcut
    tail = translate_tail(strip_prefix(body))
    if not tail:
        tail = translate_segment(body.split("/")[-1])
    if kind in ("AddComponentMenu", "CreateAssetMenu"):
        return "NonsensicalKit/" + package + "/" + tail
    return "Tools/NonsensicalKit/" + package + "/" + tail + shortcut


def scan_paren(text, open_index):
    depth = 0
    i = open_index
    while i < len(text):
        ch = text[i]
        if ch == '"':
            i += 1
            while i < len(text):
                if text[i] == "\\":
                    i += 2
                    continue
                if text[i] == '"':
                    break
                i += 1
        elif ch == "(":
            depth += 1
        elif ch == ")":
            depth -= 1
            if depth == 0:
                return i + 1
        i += 1
    return len(text)


def string_spans(text):
    spans = []
    i = 0
    while i < len(text):
        if text[i] != '"':
            i += 1
            continue
        start = i
        i += 1
        while i < len(text):
            if text[i] == "\\":
                i += 2
                continue
            if text[i] == '"':
                spans.append((start, i + 1, text[start + 1 : i]))
                i += 1
                break
            i += 1
    return spans


def find_attributes(text):
    names = {
        "MenuItem",
        "AddComponentMenu",
        "CreateAssetMenu",
        "ContextMenu",
        "PathNodeFeatureMenu",
    }
    found = []
    i = 0
    while True:
        j = text.find("[", i)
        if j < 0:
            break
        k = j + 1
        while k < len(text) and text[k].isspace():
            k += 1
        match = re.match(r"[A-Za-z_][A-Za-z0-9_]*", text[k:])
        if not match:
            i = j + 1
            continue
        name = match.group(0)
        k += len(name)
        while k < len(text) and text[k].isspace():
            k += 1
        if name not in names or k >= len(text) or text[k] != "(":
            i = j + 1
            continue
        end = scan_paren(text, k)
        found.append((name, j, end))
        i = end
    return found


def replace_span(text, start, end, new_value):
    return text[:start] + '"' + new_value + '"' + text[end:]


def rewrite_file(path, package):
    text = open(path, encoding="utf-8", errors="replace").read()
    original = text
    edits = []
    for name, start, end in find_attributes(text):
        body = text[start:end]
        if name == "CreateAssetMenu":
            quoted = re.search(r'menuName\s*=\s*("(?:\\.|[^"\\])*")', body)
            if not quoted:
                continue
            old = quoted.group(1)[1:-1]
            new = rewrite(name, old, package)
            if new != old:
                q_abs = start + quoted.start(1)
                edits.append((q_abs, q_abs + len(quoted.group(1)), new, name, old))
            continue
        spans = string_spans(body)
        if not spans:
            continue
        rel_start, rel_end, old = spans[0]
        new = rewrite(name, old, package)
        if new != old:
            edits.append((start + rel_start, start + rel_end, new, name, old))
    for match in re.finditer(
        r"(?:const|static readonly)\s+string\s+\w*Menu\w*\s*=\s*(\"(?:\\.|[^\"\\])*\")",
        text,
    ):
        quoted = match.group(1)
        old = quoted[1:-1]
        new = rewrite("MenuItem", old, package)
        if new != old:
            q_abs = match.start(1)
            edits.append((q_abs, q_abs + len(quoted), new, "MenuPath", old))
    for match in re.finditer(r'new GUIContent\(\s*("(?:\\.|[^"\\])*")', text):
        quoted = match.group(1)
        old = quoted[1:-1]
        new = rewrite("GenericMenu", old, package)
        if new != old:
            q_abs = match.start(1)
            edits.append((q_abs, q_abs + len(quoted), new, "GenericMenu", old))
    edits.sort(key=lambda item: item[0], reverse=True)
    seen = set()
    changes = []
    for q_abs, q_end, new, kind, old in edits:
        if q_abs in seen:
            continue
        seen.add(q_abs)
        text = replace_span(text, q_abs, q_end, new)
        changes.append((kind, old, new))
    if text != original:
        with open(path, "w", encoding="utf-8", newline="\n") as handle:
            handle.write(text)
    return changes


def iter_files():
    bases = [os.path.join(root, "Kits"), os.path.join(root, "Assets", "Editor")]
    assets = os.path.join(root, "Assets")
    for name in os.listdir(assets):
        if name.startswith("NonsensicalKit"):
            bases.append(os.path.join(assets, name))
    for base in bases:
        if not os.path.isdir(base):
            continue
        for dirpath, dirnames, filenames in os.walk(base):
            dirnames[:] = [d for d in dirnames if d not in skip_parts]
            if any(part in dirpath.split(os.sep) for part in skip_parts):
                continue
            if any(bit in dirpath for bit in skip_path_bits):
                continue
            for fn in filenames:
                if fn.endswith(".cs"):
                    yield os.path.join(dirpath, fn)


def main():
    total = 0
    files = 0
    report = []
    for path in iter_files():
        package = package_of(path)
        if not package:
            continue
        changes = rewrite_file(path, package)
        if not changes:
            continue
        files += 1
        total += len(changes)
        rel = os.path.relpath(path, root)
        for kind, old, new in changes:
            report.append(rel + "\t" + kind + "\t" + old + "\t=>\t" + new)
    out = os.path.join(root, "_menu_rewrite_report.txt")
    with open(out, "w", encoding="utf-8") as handle:
        handle.write("\n".join(report))
    print("files", files, "entries", total)
    print(out)


if __name__ == "__main__":
    main()
