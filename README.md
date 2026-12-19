# Quiddre Music

Windows 上的多合一媒体程序：音频播放器 + 视频播放器 + 图片查看器 + 公版音乐商店。

- 单文件 EXE，约 0.6MB，不写注册表、不装服务，删除即卸载
- .NET Framework 4.8 + WPF，纯 C# 代码建界面，没有 XAML
- 内置 1443 首免费授权曲库（Incompetech / Kevin MacLeod，CC BY 4.0），边下边播 + 本地缓存
- ffmpeg 作为可选解码增强包：设置页一键下载，或手动放 `ffmpeg\ffmpeg.exe`

## 功能

音乐库：mp3 / flac / wav / m4a / ogg / wma，按歌曲、专辑、艺术家三种视图浏览，读 ID3 与 FLAC 标签、封面。

图片库：jpg / png / bmp / gif / webp，缩略图墙 + 查看器（缩放、平移、旋转、幻灯片）。

视频库：mp4 / mkv / avi / mov / wmv / flv，画面等比居中，控制条、全屏、字幕开关、断点续看。

音乐商店：1443 首曲目按流派筛选，试听（多连接分段下载 + 边下边播 + 缓存）、下载到“我的音乐”、在线更新曲库。

播放核心：顺序 / 单曲 / 随机循环，进度拖动，音量，快捷键（空格、左右 ±5s、上下音量、F 全屏、Esc 退出、Ctrl+O 打开）。

## 目录结构

```
src/
  QuiddreMusic.csproj   工程文件（net48 / UseWPF / 内嵌曲库）
  Program.cs            入口，TLS 与全局异常
  MainWindow.cs         主壳：布局、播放核心、快捷键、拖放
  Models.cs             MediaFile / Album / StoreTrack / Playlist / Settings
  Theme.cs              配色、控件模板、矢量图标
  Engine.cs             MediaPlayer 封装
  Ffmpeg.cs             ffmpeg 定位与调用（转封装 / 转码 / 抽字幕）
  Net.cs                多连接分段下载与边下边播
  Tags.cs               ID3v2 / FLAC / WAV 标签与时长
  Library.cs            媒体库扫描与聚合
  Subs.cs               srt / ass 字幕解析
  Store.cs              曲库加载、在线更新、试听缓存、下载
  ViewMusic.cs          音乐库三视图
  ViewPhoto.cs          图片墙与查看器
  ViewVideo.cs          视频播放界面
  ViewStore.cs          音乐商店
  ViewPlaylist.cs       歌单
  ViewSettings.cs       设置（文件夹、ffmpeg、关于）
  ViewNowPlaying.cs     正在播放页
  catalog.json          曲库索引（1443 条，构建时内嵌进 EXE）
  app.ico               图标
```

## 编译

需要 .NET SDK 与 .NET Framework 4.8 引用程序集。

```
cd src
dotnet build -c Release
```

产物：`src/bin/Release/net48/QuiddreMusic.exe`。

## 音乐商店的曲库

曲库索引来自 Incompetech 的机器可读清单（pieces.json / genre.json），转换成 catalog.json 后内嵌进程序；程序也会读取 `%APPDATA%\Quiddre Music\catalog.json`（在线更新后的版本）。

所有曲目为 CC BY 4.0 授权，可免费收听、下载与商用，使用时需署名原作者（Kevin MacLeod）。程序界面每首都标注了作者与许可。

## 版权

© 2026 Quiddre (LZM). All Rights Reserved. 30 年不闭源。

代码以 MIT License 发布，见 LICENSE。
