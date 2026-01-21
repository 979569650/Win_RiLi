应用下载：https://github.com/979569650/Win_RiLi/releases/tag/first


RiLi 日历应用开发与发布指南
================================

> 适用场景：在现有 RiLi 项目基础上进行二次开发、打包与分发  
> 使用限制：以下说明基于 Windows 环境、.NET 8 / Unity 无关、前端基于 Vite + Vue3


一、整体目录结构说明
--------------------

当前项目推荐的目录结构（仅列与开发/打包相关的关键部分）：

- `src/`
  - `RiLi.App/`：WinForms 主程序（托盘、主窗体、大托盘等全部 C# 代码）
  - `RiLi.Web/`：前端页面（Vue3 + Vite，最终会构建成静态文件给 WinForms 使用）
- `release/`
  - 用于**发布成品**存放位置（打包后的 exe 及相关文件），此目录会被 Git 忽略
- 其他
  - `.gitignore`：已经配置好忽略 `bin/obj/dist/release/node_modules` 等构建产物

约定：
- **开发只改 `src/` 下面的代码**，不直接往 `release/` 里手动复制文件。
- **提交 Git 时不包含任何打包后的文件**（release / bin / obj / dist / node_modules 等）。


二、环境准备
------------

1. 必备软件
- Windows 10/11
- .NET SDK 8.0（或项目 csproj 中指定的版本）
- Node.js 18+（建议 LTS，前端构建用）
- 一个 C# IDE（推荐 Visual Studio / Rider / VS Code + C# 扩展）

2. 首次克隆仓库后

```bash
git clone <你的仓库地址>
cd RiLi
```


三、前端（RiLi.Web）开发与构建
-----------------------------

> 适用场景：修改日历 UI、样式、交互等前端部分。  
> 使用限制：必须安装 Node.js，依赖管理使用 npm（如需 pnpm/yarn 自行统一）。

1. 安装依赖

```bash
cd src/RiLi.Web
npm install
```

2. 本地前端开发（纯前端调试）

```bash
cd src/RiLi.Web
npm run dev
```

- 默认会启动 Vite 开发服务器（如 http://localhost:5173）。  
- 可在浏览器中直接访问做前端开发调试。

3. 前端构建（给 WinForms 使用的静态文件）

```bash
cd src/RiLi.Web
npm run build
```

构建完成后，一般会生成 `dist/` 目录（具体路径以 `vite.config.ts` 为准），  
WinForms 项目会在发布/构建时，把这些静态文件复制到 `RiLi.App` 指定的 `wwwroot` 目录。


四、WinForms 主程序（RiLi.App）开发
----------------------------------

> 适用场景：修改托盘逻辑、大托盘显示、窗口行为、图标、持久化配置等。  
> 使用限制：基于 .NET WinForms，需在 Windows 上开发和运行。

1. 打开项目

- 用 Visual Studio / Rider 等，打开解决方案或直接打开 `src/RiLi.App`。
- 主要代码位置示例：
  - 托盘和应用上下文：[RiLiApplicationContext.cs](file:///d:/code/RiLi/src/RiLi.App/RiLiApplicationContext.cs)
  - 主窗体逻辑：[MainForm.cs](file:///d:/code/RiLi/src/RiLi.App/MainForm.cs)
  - 大托盘窗口：[BigTrayForm.cs](file:///d:/code/RiLi/src/RiLi.App/BigTrayForm.cs)
  - 应用配置持久化：[AppSettings.cs](file:///d:/code/RiLi/src/RiLi.App/AppSettings.cs)

2. 本地调试运行

直接在 IDE 中设 `RiLi.App` 为启动项目，F5 运行：

- 右下角系统托盘会显示应用图标；
- 左键/右键托盘图标，可打开主窗口或大托盘，并切换相关设置；
- 大托盘位置、开关状态等会持久化保存。


五、应用图标生成与使用
----------------------

> 适用场景：重新生成应用图标（app.ico），更换 UI 风格。  
> 使用限制：依赖 PowerShell + System.Drawing，仅在 Windows 上执行。

1. 图标生成脚本

项目根目录下有 `generate_icon.ps1`，用于生成 `app.ico`：

```powershell
cd d:\code\RiLi
powershell -ExecutionPolicy Bypass -File .\generate_icon.ps1
```

执行完成后会在项目中生成/更新 `app.ico`，  
`RiLi.App.csproj` 已经配置好将其作为应用程序图标。


六、打包与发布（单机版）
------------------------

> 适用场景：给非开发人员提供可直接运行的程序（如发给同事使用）。  
> 使用限制：下面命令示例基于 .NET 8，目标平台为 win-x64，可按需调整。

整体流程：
1. 确保前端已经构建完成（`npm run build`）
2. 使用 `dotnet publish` 生成发布文件
3. 将发布文件复制/整理到 `release/` 目录下对外分发

1. 确保前端构建完成

```bash
cd src/RiLi.Web
npm run build
```

2. 发布 WinForms 应用

```bash
cd d:\code\RiLi\src\RiLi.App
dotnet publish -c Release -r win-x64 --self-contained false -o ..\..\release\RiLi
```

说明：
- `-c Release`：使用 Release 配置构建；
- `-r win-x64`：目标运行时为 64 位 Windows；
- `--self-contained false`：依赖系统已安装 .NET 运行时（如需完全绿色版，可改成 `true`，体积会变大）；
- `-o ..\..\release\RiLi`：输出到仓库的 `release/RiLi` 目录。

执行完成后，`release/RiLi` 目录下会包含：
- 可执行文件（如 `RiLi.App.exe` 或类似名称）；
- 运行所需的 .dll、配置文件、前端静态资源等。


七、分发与使用说明
------------------

> 适用场景：将打包好的程序发给其他人使用。  
> 使用限制：目标机器需满足对应的 .NET 运行时要求（取决于发布方式）。

1. 分发方式

- 将整个 `release/RiLi` 文件夹打 zip 包发送给对方；
- 对方解压后，直接双击主 exe 运行即可。

2. 使用要点

- 程序启动后会常驻托盘；
- 右键托盘可设置大托盘开关、位置（左侧 / 右侧）等；
- 设置会自动保存，下次启动自动生效；
- 大托盘设计为**始终显示**，不会因为点击开始菜单、日期/时间区域而自行消失。


八、开发规范与注意事项
----------------------

1. 代码相关

- C# 代码遵循：  
  - 类/公共方法：帕斯卡命名法（如 `MainForm`, `ShowAsPopup`）  
  - 字段/参数：驼峰命名法（如 `notifyIcon`, `bigTrayForm`）
- 避免在 `Update` 类似高频回调中做重型操作（虽为 WinForms，但同理，定时器回调注意性能）。
- 所有组件引用尽量缓存，避免频繁 `GetComponent` / `FindWindow` 等。

2. 配置与持久化

- 应用设置统一通过 `AppSettings`（JSON）进行读写；
- 不在代码中硬编码敏感信息；
- 如需新增配置项，建议：
  - 在 `AppSettings` 中添加属性；
  - 在相关 UI 中增加读写逻辑；
  - 注意默认值和向下兼容。

3. Git 提交建议

- 不要提交：
  - `bin/`、`obj/`、`dist/`、`node_modules/`、`release/` 等构建产物；
- 提交前可手动检查：

```bash
git status
```

确认只有源码和配置发生变化再提交。


九、常见问题 FAQ
----------------

1. 托盘图标不显示 / 程序已经在运行？

- 可能程序最小化到托盘但被折叠了，可以展开系统托盘区域查看；
- 确认是否有多个实例在运行，必要时在任务管理器中结束旧进程后重新启动。

2. 大托盘位置不对 / 被其他窗口遮挡？

- 程序内部有定时检查和纠正逻辑，正常情况下会自动回到任务栏附近；
- 如发生异常，可尝试：
  - 右键托盘关闭大托盘再重新开启；
  - 退出程序后重新启动。

3. 修改前端后，WinForms 中页面没有变化？

- 确认已经执行：

```bash
cd src/RiLi.Web
npm run build
```

- 然后重新发布或在调试模式下重新运行 WinForms 程序。


十、二次开发扩展建议
--------------------

- 新增功能时，尽量保持：
  - 前端交互在 `RiLi.Web` 内实现；
  - 桌面行为（托盘、大托盘、系统集成）在 `RiLi.App` 内实现；
- 复杂功能（如新增配置页、快捷键支持等），建议先画出简单流程图，再落地到：
  - 前端：页面 + API 调用（如有）；
  - 后端/桌面：设置读写 + 状态管理。


附录：常用命令速查
------------------

```bash
# 克隆项目
git clone <repo>
cd RiLi

# 安装前端依赖
cd src/RiLi.Web
npm install

# 前端开发
npm run dev

# 前端构建
npm run build

# 发布 WinForms 应用（生成 release/RiLi）
cd d:\code\RiLi\src\RiLi.App
dotnet publish -c Release -r win-x64 --self-contained false -o ..\..\release\RiLi
```

