<div align="center">

<img src="./待机呼吸.gif" width="128" alt="正在打盹的银渐层桌面猫">

# 桌面猫 · DesktopCat

听歌时陪你打拍子，专注时帮你记着休息的时间。

**[下载 Windows 版 ZIP](https://github.com/Qin-Xiao-Dream/DesktopCat/releases/download/v0.7.4/DesktopCat-0.7.4-win-x64.zip)**　·　[单文件 EXE](https://github.com/Qin-Xiao-Dream/DesktopCat/releases/download/v0.7.4/DesktopCat-0.7.4-win-x64.exe)　·　[版本说明](https://github.com/Qin-Xiao-Dream/DesktopCat/releases/tag/v0.7.4)

Windows 11 x64　·　v0.7.4 试用版　·　免安装　·　无需账号

</div>

桌面猫是一只可以常驻 Windows 桌面的像素猫。把它拖到屏幕角落，鼠标靠近就能切歌、暂停播放或开始一轮专注。移开鼠标，面板收起，猫咪留下。它有一些小习惯，留给你慢慢发现。

## 第一次见面

1. 下载上方的 **Windows 版 ZIP**，右键选择「全部解压」，双击里面的 **桌面猫.exe**。也可以直接运行单文件 EXE。GitHub 标有 Source code 的压缩包是给开发者用的。
2. 给它取个名字，点击「开始陪伴」。不播放音乐也能看到它。
3. 鼠标移到猫咪身上，点音符控制音乐，点秒表打开番茄钟。点右上角的设置图标可以改名、调整时长或关闭常驻。
4. 右键猫咪或任务栏托盘里的猫头像，选择「退出」。更新前请先退出旧版，再运行新文件。

<div align="center">
<img src="./music.png" width="264" alt="音乐遥控面板，显示歌名、歌手和播放控制">　<img src="./timer.png" width="264" alt="番茄钟面板，显示剩余时间和暂停按钮">
</div>

## 陪你做什么

| 场景 | 用法 |
| --- | --- |
| 一边学习一边听歌 | 默认跟随 Windows 当前播放器。想避免切到浏览器视频，右键打开「播放器」并指定来源。指定播放器退出后，桌面猫不会接管其他来源。 |
| 专注一会儿 | 默认专注 25 分钟、休息 5 分钟。可暂停、继续、结束。到点仅提醒一次，音乐照常播放，下一轮由你决定何时开始。 |
| 安静陪伴 | 默认常驻。没有播放且闲置约 90 秒后会打盹，入睡秒数设为 0 可关闭。关闭常驻后，没有媒体会话和计时就会缩回托盘。 |

## 常见问题

**找不到猫咪了？** 点任务栏右下角「∧」中的猫头像，或再双击一次程序。若旧版还在运行，请先从托盘退出旧版。

**音乐按钮是灰色的？** 先让播放器播放一首歌。桌面猫使用 Windows 系统媒体会话，只有播放器提供的命令才可用。同一个浏览器的多个标签页可能无法区分。已在酷狗音乐上读取到曲名、歌手和播放状态，其他播放器的支持情况可能不同。

**双击没有反应？** 当前版本在 Windows 11 x64 上测试，依赖 .NET Framework 4.8 或更高版本。程序尚未做代码签名。遇到安全提示时请核对下载来源，不要关闭系统防护。启动问题可在 [Issues](https://github.com/Qin-Xiao-Dream/DesktopCat/issues) 反馈，请注明 Windows 版本、桌面猫版本、操作步骤，以及是否出现过取名窗口。可附启动日志最后几行，发送前请遮盖个人信息。

## 本地数据

桌面猫不录音，不保存听歌历史或鼠标轨迹，不自动上传数据，不默认开机启动。番茄钟和桌宠动画可离线使用。退出后不会恢复正在进行的计时。

| 文件 | 用途 |
| --- | --- |
| `%LOCALAPPDATA%\DesktopCat\name.txt` | 猫咪名字 |
| `%LOCALAPPDATA%\LittleArthur\options.txt` | 位置、时长、常驻和播放器偏好 |
| `%LOCALAPPDATA%\DesktopCat\startup.log` | 本地启动排查记录 |

## 从源码构建

项目使用 C#、WPF 和 Windows 系统媒体接口。开发环境为 Windows 11 x64、.NET Framework 4.8、Windows SDK 10.0.22621.0。在仓库根目录打开 PowerShell，执行以下命令。

```powershell
.\src\build.ps1
```

生成的 `桌面猫.exe` 位于仓库根目录，图集和图标已嵌入，无需额外安装 NuGet 包。

<details>
<summary>开发测试</summary>

测试会在仓库的上一级目录创建 work，短暂显示窗口并注册一个临时系统媒体会话。测试配置与日常配置分开保存。

```powershell
.\src\build.ps1 -Test
Push-Location ..\work
.\test.exe
Pop-Location
```

</details>
