# NonsensicalSamples

这是一个完整的 Unity 工程（2021.3.45f2），用来改 NonsensicalKit 各包，并统一维护它们的示例。包通过本地路径挂进工程，在 Unity 里改包内脚本和资源会直接写到 `Kits`。示例放在工程的 `Assets` 里编辑，避免直接改包内 `Samples~` 导致 guid 乱变。

## 包引用

`Kits` 是 [NonsensicalKit](https://github.com/NonsensicalHub/NonsensicalKit) 的 git 子仓库。`Packages/manifest.json` 用本地路径引用其中的 UPM 包，例如：

```json
"com.nonsensicallab.nonsensicalkit.core": "file:../Kits/com.nonsensicallab.nonsensicalkit.core"
```

改包就在这个工程里改对应目录，提交时进 `Kits` 子仓库。克隆本仓库后需要把子仓库拉下来：

```bash
git submodule update --init --recursive
```

## 示例

每个包的示例在 `Assets/NonsensicalSamples/` 下，文件夹名与包对应：

| 工程内示例 | 包 |
| --- | --- |
| `Assets/NonsensicalSamples/NonsensicalKit.Frame` | `Kits/com.nonsensicallab.nonsensicalkit.frame` |
| `Assets/NonsensicalSamples/NonsensicalKit.<Name>` | `Kits/com.nonsensicallab.nonsensicalkit.<name>` |

工程里已经配好这些示例，用 Unity 打开即可直接看场景和资源。`DagLogic` 没有对应示例目录。Core 的 NaughtyAttributes 示例在 `Assets/NonsensicalSamples/NonsensicalKit.Core/NaughtyAttributes`。CineShot 已并入 ScriptAnimation，运镜示例在 `Assets/NonsensicalSamples/NonsensicalKit.ScriptAnimation/CineDemo`。

## 覆盖回包

改完示例后，在编辑器菜单执行 **Tools / 示例覆盖到包里**。

工具会把 `Assets/NonsensicalSamples/NonsensicalKit.*` 整目录（含 `.meta`）写进对应包的 `Samples~`：先清空目标目录，再复制进去。`Assets/Settings` 和示例里的 `XCharts` 不会复制。确认对话框里会列出即将覆盖的包。

脚本在 `Assets/Editor/SyncPackageSamples.cs`，留在宿主工程里，不打进 kit 包。
