# -*- coding: utf-8 -*-
import os
import re

root = r"C:\Users\24794\Desktop\Workspace\Unity\01_Tony\NonsensicalKit"
skip = ("NaughtyAttributes", "ThirdParty", "Plugins", "XCharts", "WebGLSupport", "LoopScrollRect-master")
pkgs = ("Core", "Gameplay", "DigitalTwin", "UGUI", "WebGL", "Simulation", "CineShot", "ScriptAnimation", "WarehouseSimulation", "Frame")
bases = [os.path.join(root, "Kits"), os.path.join(root, "Assets", "Editor")]
for name in os.listdir(os.path.join(root, "Assets")):
    if name.startswith("NonsensicalKit"):
        bases.append(os.path.join(root, "Assets", name))

attr = re.compile(r"\[(MenuItem|AddComponentMenu|CreateAssetMenu|ContextMenu|PathNodeFeatureMenu)\s*\((.*?)\)", re.S)
menu_name = re.compile(r'menuName\s*=\s*"((?:\\.|[^"\\])*)"')
first_string = re.compile(r'"((?:\\.|[^"\\])*)"')
bad = []
for base in bases:
    if not os.path.isdir(base):
        continue
    for dirpath, dirnames, filenames in os.walk(base):
        dirnames[:] = [d for d in dirnames if d not in skip]
        if any(p in dirpath.split(os.sep) for p in skip):
            continue
        if os.path.join("Assets", "TextMesh Pro") in dirpath or os.path.join("Assets", "ThirdParty") in dirpath:
            continue
        for fn in filenames:
            if not fn.endswith(".cs"):
                continue
            fp = os.path.join(dirpath, fn)
            text = open(fp, encoding="utf-8", errors="replace").read()
            for m in attr.finditer(text):
                kind, args = m.group(1), m.group(2)
                if kind == "CreateAssetMenu":
                    sm = menu_name.search(args)
                    if not sm:
                        continue
                    value = sm.group(1)
                else:
                    sm = first_string.search(args)
                    if not sm:
                        continue
                    value = sm.group(1)
                rel = os.path.relpath(fp, root)
                if value == "":
                    continue
                if kind == "ContextMenu":
                    if "/" in value:
                        bad.append(rel + " ContextMenu slash " + value)
                    continue
                if kind == "PathNodeFeatureMenu":
                    if "/" in value:
                        bad.append(rel + " feature slash " + value)
                    continue
                if kind == "MenuItem":
                    if value.startswith("CONTEXT/"):
                        continue
                    if not value.startswith("Tools/NonsensicalKit/"):
                        bad.append(rel + " MenuItem root " + value)
                        continue
                    seg = value.split("/")
                    if len(seg) < 4 or seg[2] not in pkgs:
                        bad.append(rel + " MenuItem pkg " + value)
                    continue
                if not value.startswith("NonsensicalKit/"):
                    bad.append(rel + " " + kind + " root " + value)
                    continue
                seg = value.split("/")
                if len(seg) < 3 or seg[1] not in pkgs:
                    bad.append(rel + " " + kind + " pkg " + value)
print("bad", len(bad))
for line in bad:
    print(line)
