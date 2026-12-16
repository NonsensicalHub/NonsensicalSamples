import os
import re
from collections import Counter

root = r"C:\Users\24794\Desktop\Workspace\Unity\01_Tony\NonsensicalKit"
skip_parts = (
    "NaughtyAttributes",
    "ThirdParty",
    "Plugins",
    "TextMesh Pro",
    "XCharts",
    "WebGLSupport",
    "LoopScrollRect-master",
)
bases = [os.path.join(root, "Kits"), os.path.join(root, "Assets", "Editor")]
assets = os.path.join(root, "Assets")
for name in os.listdir(assets):
    if name.startswith("NonsensicalKit"):
        bases.append(os.path.join(assets, name))

attr = re.compile(
    r"(MenuItem|AddComponentMenu|CreateAssetMenu|ContextMenu|ContextMenuItem)\s*\((.*?)\)",
    re.S,
)
string_re = re.compile(r'"((?:\\.|[^"\\])*)"')
menu_name_re = re.compile(r'menuName\s*=\s*"((?:\\.|[^"\\])*)"')

rows = []
for base in bases:
    if not os.path.isdir(base):
        continue
    for dirpath, dirnames, filenames in os.walk(base):
        dirnames[:] = [d for d in dirnames if d not in skip_parts]
        if any(part in dirpath for part in skip_parts):
            continue
        for fn in filenames:
            if not fn.endswith(".cs"):
                continue
            fp = os.path.join(dirpath, fn)
            text = open(fp, encoding="utf-8", errors="replace").read()
            for m in attr.finditer(text):
                kind, args = m.group(1), m.group(2)
                sm = menu_name_re.search(args) or string_re.search(args)
                if not sm:
                    continue
                rel = os.path.relpath(fp, root).replace("\\", "/")
                rows.append((kind, sm.group(1), rel))

print("TOTAL", len(rows))
print("COUNTS", dict(Counter(k for k, _, _ in rows)))
seen = set()
out = os.path.join(root, "_menu_strings.txt")
with open(out, "w", encoding="utf-8") as f:
    for kind, s, rel in rows:
        key = (kind, s)
        if key in seen:
            continue
        seen.add(key)
        f.write(f"{kind}\t{s}\n")
print("UNIQUE", len(seen))
print(out)
