# BetterTrumpet 简体中文汉化版 — 交付说明

> 基于 [1768085833/BetterTrumpet](https://github.com/1768085833/BetterTrumpet)（上游 [xammen/BetterTrumpet](https://github.com/xammen/BetterTrumpet) v3.5.1，MIT 许可）制作。

## 一、成果概览

| 项目 | 状态 |
|---|---|
| 中文资源覆盖率 | **767 / 767 条（100%）**，补全 219 条新增功能文案 |
| 编译结果 | ✅ 成功（0 错误），已生成中文卫星程序集 |
| 中文资源验证 | ✅ 从 `zh-CN\BetterTrumpet.resources.dll` 读回 767 条，内容正确 |
| 可运行便携版 | ✅ `Build\Release\`（双击 `BetterTrumpet.exe` 即用） |
| 便携 zip | ✅ `dist\BetterTrumpet-3.5.1-zh-CN-portable.zip` |
| 安装包 exe | ✅ 已生成 `dist\BetterTrumpet-3.5.1-setup.exe`（48.8 MB，Inno Setup 7.1.1 编译，无警告；未签名） |

## 二、修改的文件清单

| # | 文件 | 改动 |
|---|---|---|
| 1 | `EarTrumpet\Properties\Resources.zh-CN.resx` | **核心**：新增 219 条中文翻译（548 → 767，100%） |
| 2 | `EarTrumpet\SettingsWeb\src\App.tsx` | 2 处 `aria-label` 直接硬编码（加载/导航）改为中文 |
| 3 | `EarTrumpet\UI\Controls\ColorPickerPopup.cs` | 1 处 `ToolTip`（取色）改为中文 |
| 4 | `EarTrumpet\UI\Views\FlyoutWindow.xaml` | 1 处 `ToolTip="Pin window"` → "固定窗口" |
| 5 | `installer.iss` | 新增 `chinesesimplified` 语言 + 5 条中文自定义消息；文件转为 UTF-8 BOM |
| 6 | `installer_langs\ChineseSimplified.isl` | **Inno Setup 7.1 官方简体中文语言文件**（UTF-8 无 BOM，21516 字节，`简体中文`/`$0804`/`936`） |

> 前端 `payload.labels.xxx || "英文"` 中的 `|| "英文"` 是**回退值**，主路径由 C# 端从 resx 传入中文，不影响显示。

## 三、复现构建

环境要求：Windows 10/11、.NET 8 SDK、Node.js 20+（本机 Node v22 通过）。

```powershell
dotnet build EarTrumpet\EarTrumpet.csproj -c Release -r win-x86 --self-contained `
  -p:Platform=x86 -p:OutputPath="..\Build\Release" `
  -p:DisableGitVersionTask=true -p:GenerateGitVersionInformation=false `
  -p:UpdateAssemblyInfo=false -p:GitVersion_MajorMinorPatch=3.5.1
```

> 说明：从 GitHub 下载的 zip 没有 `.git`，GitVersion 会报错。若有 `.git` 仓库，可去掉最后 4 个 `-p:` 参数。构建时 `SettingsWeb`（React 前端）会被 `npm.cmd` 自动安装与编译。

## 四、运行

- **便携版**：解压 `dist\BetterTrumpet-3.5.1-zh-CN-portable.zip`，双击 `BetterTrumpet.exe`。
- 应用**跟随系统 UI 语言**加载资源：中文 Windows 自动显示中文；英文系统默认英文。
- 依赖：.NET 8 运行时与 WebView2（自包含构建已内置运行时；WebView2 需系统提供，Win11/最新 Win10 自带）。

## 五、打包安装程序（需自行补一步）

本机未安装 Inno Setup，故未生成安装包 exe。**Inno Setup 6.x 和 7.1 均可编译本脚本**（7.1 有 64/32 位版，且官方强调对 Inno 6 脚本最大向后兼容，可与 6 共存；7.1 安装包已自带简体中文语言文件）。

1. 安装 [Inno Setup 7.1](https://jrsoftware.org/isdl.php)（或 6.x）。
2. 确认 `installer_langs\ChineseSimplified.isl` 与 `installer.iss` 保持相对目录结构（脚本用相对路径 `MessagesFile` 引用）。
3. 先完成第三节构建（生成 `Build\Release\`），再执行：
   ```powershell
   # Inno Setup 7.1（64 位版默认路径）
   & "C:\Program Files\Inno Setup 7\ISCC.exe" installer.iss
   # 若装的是 6.x：
   # & "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer.iss
   ```
   产物：`dist\BetterTrumpet-3.5.1-setup.exe`，安装向导含简体中文。
4. （可选）若希望改用 7.1 **自带**的语言文件，可把 `installer.iss` 中该行改为
   `Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"`，从而不依赖仓库内的 vendor 文件。

## 六、已知限制与风险

1. **CLI（`bt` 命令）输出仍为英文**：建议保留，避免破坏脚本/JSON 解析兼容性。
2. **动态内容仍英文**：公告（Announcements）、更新检查从远端 JSON/GitHub 拉取，属运行时内容，无法本地化。
3. **品牌名未改**：`BetterTrumpet` 保留原名。二次分发建议改名，避免商标/名称混淆（见第七节）。
4. **图标/枚举/单位未动**：如 `5 FPS`、`Content="WidthAndHeight"`、`&#xE...`（Segoe 图标码点）非文案。
5. **字体与布局需实机走查**：中文比英文长，个别按钮/标签可能溢出或截断。
6. **安装包未编译验证**：`installer.iss` 与 `.isl` 未在本机用 ISCC 实际编译过；首次打包请留意 Inno 版本与语言文件匹配（7.0.2 起对 `.iss/.isl` 无效字节更严格，本仓库的 `.isl` 已是无 BOM 的官方版，`.iss` 为 UTF-8 BOM，均符合要求）。

## 七、许可与合规（重要）

- 项目为 **MIT 许可**：可修改与分发，但**必须保留原版权声明与 `LICENSE` 文件**，并注明"基于 BetterTrumpet/EarTrumpet 修改"。
- 若公开发布，建议将产品名改为自定义名称，并在致谢中说明来源，降低与他人项目混淆的风险。
- Inno Setup 7 用于**商业**用途需购买商业许可；个人 / 开源免费使用不受影响。

## 八、回滚与维护

- 原始中文资源备份：`EarTrumpet\Properties\Resources.zh-CN.resx.bak`。
- 翻译语料与合并脚本保留在 `i18n_tools\`（`_i18n_translated.json` / `_i18n_missing.json` / `_apply_translations.ps1`），便于上游更新后增量合并。
- 上游更新后，重新导出 `Resources.resx` 与 `zh-CN.resx` 差集、补译、再执行合并即可。
