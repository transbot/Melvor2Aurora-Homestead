![Melvor2Aurora · Homestead / 农牧总管](media/cover.png)

# Melvor2Aurora-Homestead

**02 / Homestead · 农牧总管 · v0.1.0**
[English](#english) · [简体中文](#简体中文) · [Screenshots / 游戏截图](#screenshots) · [Downloads / 下载](https://github.com/transbot/Melvor2Aurora-Homestead/releases/latest) · [Source / 源码](https://github.com/transbot/Melvor2Aurora-Homestead)

## English

Check crops, seed supplies, the grain mill and your animals without switching screens. Press **F7** after loading a character. Press **F7** again or **Esc** to close.

- Water eligible plots, harvest ripe crops or pet animals that want attention. Each button runs once. If your bank fills up, free some space and press Harvest again.
- Review repair costs before spending materials or gold. The quote covers the pens you can afford together. Confirm to pay or cancel to leave them alone. If the price or a pen changes, review the new quote.
- Adjust the low-stock warning for seeds used by planted or selected crops. Set it to zero to turn it off. The threshold lasts for this character session.
- Actions affect the current save. Uninstalling will not undo a harvest, a repair or any other action. No unattended farming, purchases or automatic repairs.

### Screenshots

See the repair estimate, seed warning and crop timer in the same panel. Captured in a test save with v0.1.0. Select any image to view it at full size. [Gallery on GitHub](https://github.com/transbot/Melvor2Aurora-Homestead/tree/main/media/screenshots)

| English | 简体中文 |
| :---: | :---: |
| [![Homestead · English](media/screenshots/en_GB.png)](media/screenshots/en_GB.png) | [![Homestead · 简体中文](media/screenshots/zh_CN.png)](media/screenshots/zh_CN.png) |

| 日本語 | 한국어 |
| :---: | :---: |
| [![Homestead · 日本語](media/screenshots/ja_JP.png)](media/screenshots/ja_JP.png) | [![Homestead · 한국어](media/screenshots/ko_KR.png)](media/screenshots/ko_KR.png) |

<details>
<summary>More screenshots · Deutsch, Français, Español, Português (Brasil)</summary>

| Deutsch | Français |
| :---: | :---: |
| [![Homestead · Deutsch](media/screenshots/de_DE.png)](media/screenshots/de_DE.png) | [![Homestead · Français](media/screenshots/fr_FR.png)](media/screenshots/fr_FR.png) |

| Español | Português (Brasil) |
| :---: | :---: |
| [![Homestead · Español](media/screenshots/es_ES.png)](media/screenshots/es_ES.png) | [![Homestead · Português (Brasil)](media/screenshots/pt_BR.png)](media/screenshots/pt_BR.png) |

</details>

### Windows installation

Tested with Melvor Idle 2 v0.11.9-alpha.7 on Windows x64. The panel supports 13 languages.

1. Back up your saves and exit Melvor Idle 2. Download and extract [**Melvor2Aurora-Homestead-0.1.0-win64.zip**](https://github.com/transbot/Melvor2Aurora-Homestead/releases/latest) into its own folder outside the game. The Aurora loader is included.
2. Double-click `install.cmd`. The installer **automatically searches your Steam libraries** for Melvor Idle 2.

   - **One installation** — Check the path and press **Enter** to confirm.
   - **Several installations** — Type the number next to the version you play (Retail or Playtest) and press **Enter**. Pressing **Enter** alone cancels.
   - **Your game isn't listed** — In your Steam Library, right-click the game and choose **Manage → Browse local files**. Copy the path to the folder containing `Melvor2.exe`. If other installations are listed, type `M` and press **Enter** first. Paste the path at the folder prompt and press **Enter**.

3. Launch the game as usual. Shortcuts are inactive on the title screen and during offline progress. If another Aurora panel is open, switching panels closes it.
4. Keep the extracted folder. To uninstall, exit the game and run `uninstall.cmd` from that folder. It also searches your Steam libraries. Confirm the same installation. Keep other Aurora modules in separate folders.

**Optional** · From Command Prompt, run `install.cmd -Target Retail` or `install.cmd -Target Playtest`. You can also drag the game folder containing `Melvor2.exe` onto `install.cmd`.

**Language and updates** · The panel follows the game language. [Aurora Localization](https://github.com/transbot/Melvor2Aurora-Localization) is optional. If a game update removes startup files, close the game and run the installer again. If it reports an unfamiliar or changed file, stop and keep the error message. Avoid overwriting game files by hand.

**[Feedback](https://github.com/transbot/Melvor2Aurora-Homestead/issues)** · Include the game and module versions, language, steps, expected and actual results. Remove personal details before sharing a screenshot. Please do not attach your save or game files.

**Build from source** · Windows x64, .NET 10 SDK, Python 3.12 and the managed files from your own game installation. Run `python -B -m unittest discover -s tests` and `dotnet run --project tests/Logic.csproj -c Release` for offline checks. Run `.\build.ps1 -ManagedDir $ManagedDir` in PowerShell after setting `$ManagedDir` to the folder containing `GamesByMalcs.Melvor2.dll` and `GodotSharp.dll`. The single Windows ZIP is written to `artifacts/release`.

An unofficial community mod for Melvor Idle 2. Code licensed under [MIT](LICENSE). Game artwork and trademarks belong to their respective owners.

---

## 简体中文

进入角色后按 **F7**，在一个窗口里查看作物、种子库存、磨坊和牧场。再按 **F7** 或 **Esc** 关闭。

- 点一次按钮，就能给可浇水的地块浇水、收获成熟作物，或抚摸想要互动的动物。仓库满了，腾出空间后再点收获即可。
- 维修前先看各座围栏的费用。清单只列出当前材料和金币够一起修好的围栏。点确认才会扣费，也可以取消。费用变了或围栏重建了，需要重新确认。
- 可为已种植或已选作物的种子设置库存提醒，设为 0 就能关闭。每次进入角色后可以单独设置。
- 操作会影响当前角色的存档。卸载无法撤销收获或退还维修费用。插件不会在后台种植、购买或自动维修。

### 在 Windows 上安装

已在 Windows x64 的《梅尔沃放置 2》v0.11.9-alpha.7 测试。面板支持 13 种语言。

1. 备份存档并退出游戏。把 [**Melvor2Aurora-Homestead-0.1.0-win64.zip**](https://github.com/transbot/Melvor2Aurora-Homestead/releases/latest) 完整解压到游戏目录外的单独文件夹。压缩包自带 Aurora 加载组件。
2. 双击 `install.cmd`。安装程序会**自动查找 Steam 游戏库**中的《梅尔沃放置 2》。

   - **只找到一份**：确认目录无误，直接按**回车**。
   - **找到多份**：输入平时玩的版本（正式版或 Playtest 测试版）前面的编号，再按**回车**。不输入编号直接回车会取消操作。
   - **没找到你玩的版本**：在 Steam 库中右键点击游戏，选择**管理 → 浏览本地文件**，复制包含 `Melvor2.exe` 的文件夹路径。若列出了其他版本，先输入 `M` 并按回车。看到输入目录的提示后，粘贴路径并按回车。

3. 照常启动游戏。在标题界面和离线结算期间，快捷键不生效。切换到另一个 Aurora 独立面板时，前一个面板会自动关闭。
4. 请保留解压目录。卸载时先退出游戏，再在该目录运行 `uninstall.cmd`。卸载程序也会自动查找游戏，请确认选中当初安装的那一份。每个 Aurora 模块都应单独解压。

**其他安装方式** · 在命令提示符中运行 `install.cmd -Target Retail` 安装到正式版，或运行 `install.cmd -Target Playtest` 安装到测试版。也可以把包含 `Melvor2.exe` 的游戏文件夹拖到 `install.cmd` 上。

**语言和更新** · 面板跟随游戏语言。[Aurora 多语言插件](https://github.com/transbot/Melvor2Aurora-Localization)可按需安装。若游戏更新后缺少启动文件，请退出游戏并重新运行安装脚本。如果脚本提示存在未知文件或文件已被修改，请保留报错信息，避免手动覆盖游戏文件。

**[反馈](https://github.com/transbot/Melvor2Aurora-Homestead/issues)** · 请写明游戏及插件版本、语言、操作步骤、预期结果和实际结果。截图请先遮住个人信息，无需上传存档或游戏文件。

**从源码构建** · 需要 Windows x64、.NET 10 SDK、Python 3.12 和本机游戏中的托管程序集。离线检查可运行 `python -B -m unittest discover -s tests` 和 `dotnet run --project tests/Logic.csproj -c Release`。在 PowerShell 中，将 `$ManagedDir` 设为同时包含 `GamesByMalcs.Melvor2.dll` 和 `GodotSharp.dll` 的目录，再运行 `.\build.ps1 -ManagedDir $ManagedDir`。唯一的 Windows 安装包会输出到 `artifacts/release`。

本插件由《梅尔沃放置 2》社区制作，非官方出品。代码采用 [MIT 许可证](LICENSE)。游戏美术和商标归各自权利人所有。
