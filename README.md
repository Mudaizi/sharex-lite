# sharex-lite 1.0

极简版 ShareX：只保留 **截图 / 录屏 / 编辑器 / 历史 / 设置** 的便携单文件版本，基于 [ShareX](https://github.com/ShareX/ShareX) 22.4.0 源码改造并重新编译（Avalonia UI + .NET 10）。

- **免安装、纯便携**：单个 `sharex-lite.exe`，配置与截图都写在 exe 同目录，不污染系统
- **体积**：65.69 MB（原版完整包 200MB+）
- **界面语言**：中文，主题默认浅色

## 下载

到 [Releases](../../releases) 页下载 `sharex-lite.exe`，双击即用，无需安装 .NET 运行时。

## 功能范围

| 模块 | 说明 |
| --- | --- |
| 截图 | 区域截图（默认 `Print Screen`）、活动窗口 `Alt + Print Screen`、全屏 / 显示器；输出 JPEG，可自动复制到剪贴板 |
| 录屏 | 内置原生录制（Windows Graphics Capture），`Shift + Print Screen` 开始/停止；支持系统音频、麦克风、硬件编码、码率、HDR、摄像头叠加 |
| 编辑器 | 截图后进入内置图像编辑器，支持标注、裁剪、马赛克等常用标注 |
| 历史 | 主界面缩略图历史，单击选中、双击进编辑器 |
| 设置 | 截图文件夹 / 时间戳 / 区域捕获 / 屏幕录制器 / OCR / 图像编辑器 / 鼠标荧光笔 / 热键 / 启动与外观（含界面语言切换） |

## 构建

需要 .NET 10 SDK（Windows x64）：

```powershell
dotnet publish .\ShareX\ShareX.csproj -c Release -r win-x64 --self-contained -o .\out `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:IncludeAllContentForSelfExtract=true -p:EnableCompressionInSingleFile=true `
  -p:DebugType=None -p:DebugSymbols=false
```

产物 `out\ShareX.exe` 重命名为 `sharex-lite.exe` 即可。首次运行会在同目录生成 `sharex-lite\` 配置文件夹。

## 相对上游的改动

- 主界面导航精简为：截图 / 录屏 / 捕获后任务 / 设置 / 截图文件夹 / 录屏文件夹 / 关于
- 应用设置合并为单一「设置」窗口，语言选项并入「启动与外观」
- 删除首次启动的欢迎向导与启动动画
- 录屏固定使用内置原生录制，移除 ffmpeg 相关路径与依赖（省 158MB）
- 关闭 ReadyToRun、精简本地化资源，移除「背景移除」（ONNX 推理）与 SFTP 上传等无关模块
- 程序名 / 版本：`sharex-lite 1.0`，独立配置目录与互斥体名，不与原版 ShareX 冲突

## 许可证

本项目基于 ShareX 修改，遵循 **GNU General Public License v3.0**，见 [LICENSE.txt](LICENSE.txt)。
ShareX 版权归 ShareX 团队所有（https://github.com/ShareX/ShareX）。
