# 如何把汉化成果上传到你的 fork

本目录（`_fork_upload`）只包含**需要提交的源码/资源文件**，已按仓库原始相对路径组织。

> 不要提交构建产物：`Build/`、`dist/`、`EarTrumpet/SettingsWeb/node_modules/`、`EarTrumpet/SettingsWeb/dist/`、`EarTrumpet/obj/`、`*.resx.bak`。安装包 exe 与便携 zip 请用 GitHub Release 上传，不要放进 git。

---

## 方法 A：GitHub Desktop（图形化，推荐新手）

1. 安装 GitHub Desktop 并登录你的 GitHub 账号。
2. File → Clone repository → 选择你的 fork `1768085833/BetterTrumpet`，选一个本地目录并克隆。
3. 把本目录（`_fork_upload`）里的所有文件，按相同相对路径**覆盖复制**到克隆出来的仓库目录。
4. 切回 GitHub Desktop：左侧会列出改动文件；在左下角填 Summary（如 `chore(i18n): 补全简体中文并汉化安装程序`），点 **Commit to master**。
5. 点右上角 **Push origin** 推送到你的 fork。

---

## 方法 B：Git 命令行

前置：安装 Git for Windows（https://git-scm.com/download/win）。

```bash
# 1) 配置身份（一次即可）
git config --global user.name  "你的名字"
git config --global user.email "你的邮箱"

# 2) 克隆你的 fork
git clone https://github.com/1768085833/BetterTrumpet.git
cd BetterTrumpet

# 3) 用 _fork_upload 里的文件覆盖到当前目录（保持相对路径）
#    Windows 资源管理器里复制粘贴覆盖，或用 robocopy：
#    robocopy "<_fork_upload完整路径>" "." /E

# 4) 确认状态（只应看到下面这些改动；不应出现 Build/ dist/ node_modules/）
git status

# 5) 精确添加要提交的文件（不要用 git add -A）
git add EarTrumpet/Properties/Resources.zh-CN.resx \
        EarTrumpet/SettingsWeb/src/App.tsx \
        EarTrumpet/UI/Controls/ColorPickerPopup.cs \
        EarTrumpet/UI/Views/FlyoutWindow.xaml \
        installer.iss installer_langs/ChineseSimplified.isl \
        i18n_tools 汉化说明-zh-CN.md

# 6) 提交并推送
git commit -m "chore(i18n): 补全简体中文翻译并汉化安装程序"
git push origin master
```

> 提示：若 `git status` 里出现 `Build/` 等产物，说明有漏网的忽略规则；本项目 `.gitignore` 里写的是小写 `build/`，可自行补一行 `/Build/` 再提交。

---

## 发布安装包（可选，用 Releases）

仓库只放源码；可执行文件用 Release 附件分发：

1. 打开你的 fork 网页 → 右侧 **Releases** → **Draft a new release**。
2. Tag 填 `v3.5.1-zh-CN`（或自定），标题写「BetterTrumpet 简体中文版 3.5.1」。
3. 在附件区上传：
   - `dist/BetterTrumpet-3.5.1-setup.exe`
   - `dist/BetterTrumpet-3.5.1-zh-CN-portable.zip`
4. 写发布说明（可引用 `汉化说明-zh-CN.md`），Publish。

---

## 合规提醒

- 保留原 `LICENSE` 与版权声明，注明「基于 BetterTrumpet / EarTrumpet 修改」（MIT 许可要求）。
- 二次分发建议改产品名，避免与原项目名称混淆。
- Inno Setup 7 商业用途需商业许可；个人/开源免费。
