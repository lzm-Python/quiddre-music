# Quiddre Music

Windows 上的多合一媒体程序：音频播放器 + 视频播放器 + 图片查看器 + 公版音乐商店 + 网络电台 + 网络电视 + 简谱编辑器 + 自有格式（QIF 图片、QUM 简谱工程）。

- 单文件 EXE，约 0.8MB，不装服务，删除即卸载（仅“关联 QIF 图标 / 关联 QUM 工程”会写当前用户注册表，可一键撤销）
- .NET Framework 4.8 + WPF，纯 C# 代码建界面，没有 XAML
- 内置 1443 首免费授权曲库（Incompetech / Kevin MacLeod，CC BY 4.0），边下边播 + 本地缓存
- ffmpeg 作为可选解码增强包：设置页一键下载，或手动放 `ffmpeg\ffmpeg.exe`

## 功能

音乐库：mp3 / flac / wav / m4a / ogg / wma，按歌曲、专辑、艺术家三种视图浏览，读 ID3 与 FLAC 标签、封面。

图片库：jpg / png / bmp / gif / webp / qif，缩略图墙 + 查看器（缩放、平移、旋转、幻灯片），查看器里可一键转成 QIF。

视频库：mp4 / mkv / avi / mov / wmv / flv，画面等比居中，控制条、全屏、字幕开关、断点续看。

音乐商店：1443 首曲目按流派筛选，试听（多连接分段下载 + 边下边播 + 缓存）、下载到“我的音乐”、在线更新曲库。

收音机：启动时扫描本机是否有 FM / 电视 / SDR 调谐硬件；没有就走网络电台，25 个台按流派分类，http 直连不需要 ffmpeg，直播计时、断流自动重连、上一首/下一首换台，命令行 `radio:名称` 可直达某个台。

视频台：收音机页第二个页签，5 个公开的 HLS 直播源（DW 英文、TRT World、RT 新闻、Red Bull TV、Red Bull TV 高清）。自己拉 m3u8 分片、本地拼块、双播放器接力，绕开 Windows 解码器不跟随直播列表的限制；按网速自动挑约 1.5Mbps 的变体，命令行 `tv:名称` 直达。

简谱：侧栏“简谱”是自写简谱编辑器，键盘 1–7 打谱、0 休止，时值/附点/音区按钮，按拍比例排版（减时线、增时线、升降号、高低音点），存成自己的工程格式 `.qum`，双击工程直接回到那一首继续编。

播放核心：顺序 / 单曲 / 随机循环，进度拖动，音量，快捷键（空格、左右 ±5s、上下音量、F 全屏、Esc 退出、Ctrl+O 打开）。

## QIF —— 自有图片格式

`.qif` 是完全自研的无损图像格式，编解码都在 `Qif.cs` 里，不依赖任何外部图片库。

编码链：≤256 色走调色板；否则可逆 YCoCg 去相关 + 中值边缘预测 + 16 级纹理上下文 + 逐上下文偏差校正 + 自适应二进制算术编码。每个文件同时试一遍“逐行自适应滤波 + Deflate”，取更小的那条。文件内嵌一张长边 192 的缩略图，图片墙只解这一张。

实测无损、逐像素校验一致：照片与视频画面比同画质 PNG 小 25%–42%；纯色块与文字截图与 PNG 打平或略大 5%–20%；一批 1080p 截图合计为 PNG 的 85%。1080p 编码 0.4–0.7 秒，解码 0.1–0.25 秒。

批量转换：

```
QuiddreMusic.exe "qif:D:\照片"
```

## 简谱与 QUM 工程

`.qum` 是自研的简谱工程容器：一个文件一首曲子。结构是 4 字节魔数 `QUM1` + uint32 版本 + uint32 块数，块内再分 id 与长度；谱面以 UTF-8 JSON 存在 `SCOR` 块，`ASET` 块留给背景图与缩略图。不压缩，坏一个字节看得出来，加新块也不影响老文件。

`Qum.cs` 负责模型与读写：写盘走 `.tmp` → 旧版转 `.bak` → `File.Replace`；读盘失败自动回退 `.bak`。单实例转发用 `Local\QuiddreMusic.Qum` 互斥体 + `%APPDATA%\Quiddre Music\open.request`，已在运行的程序 1.5 秒内取走这个路径，不会开第二个窗口。

`ViewScore.cs` 是简谱页：标题 / 调号 / 拍号 / 速度输入，新建 4 小节 4/4 的空白谱，键盘 1–7 与 0 输入、退格删除、左右换小节（满小节自动接一节）、句号切附点、加减号改八度，音符按占拍比例横向排开，减时线与增时线、升降号、高低音点、小节号都画在纸面面板上，当前小节紫底高亮。已存过盘的工程每 20 秒自动保存，关窗与双击另一首之前会问要不要存。

文件关联写 `HKCU\Software\Classes\.qum` 与 `Quiddre.QUM`，图标释放到 `%APPDATA%\Quiddre Music\qum.ico`，`OPEN` 命令带 `"%1"`；第二个进程收到 `.qum` 参数直接转发给主实例后退出。

限制：单声部；暂无试听（下一里程碑用自写合成器）；没有反复记号、连音线、倚音；不导出 PNG / PDF / MIDI。

## 程序图标

`app.ico` 是墨蓝圆角底 + 金色大写 Q，Q 的圆环本身就是黑胶唱片（同心纹、中心金孔），尾巴干净、不带花纹。整张图只有墨蓝和金色，跟 Quiddre 家族的金蓝一脉；刻意不碰“深底 + 白色大写 Q”，那是 Quiddre Flash 的特征。

打包 16 / 24 / 32 / 48 / 64 / 128 六种尺寸（PNG 压缩的 ICO），四角透明。256 档没放：那一档 PNG 独立就有 126KB，会把 EXE 从 0.8MB 顶到 1.0MB，128 档放大由系统补间也够看。

## 格式图标的统一样式

四种自研格式共用一套画法：暗色圆角底板（左上淡高光、右下浅暗边）+ 纯白实心剪影，没有描边，图形占底板五成上下，只靠底色和剪影区分。

- QIF 图片：深青底，两座连着的实心山，左上一轮实心太阳
- QAF 无损音频：深铜金底，完整声波，右下一颗小钻石（无损的记号）
- QAFS 有损音频：深焰橙底，同样的完整声波，右下一个小下箭头
- QUM 简谱工程：深靛蓝底，左侧竖线连着三条等长谱行，右下角一个实心播放三角

上一版是白色纸片 + 青绿照片 + 深蓝 QIF 字母，字母在 48 像素以下会糊，整套也偏“纸片感”，已整体换掉。

`qif.ico` 打包 16 / 24 / 32 / 48 / 64 / 128 六种尺寸（PNG 压缩的 ICO），四角透明，构建时以 `EmbeddedResource` 进 EXE，运行时由 `QifIcon.EnsureFile()` 释放到 `%APPDATA%\Quiddre Music\qif.ico`；释放前逐字节比对，版本更新后旧图标不会赖在缓存里。`qaf.ico` 与 `qafs.ico` 已按同一规格切好，等编解码写进程序后启用，暂存在 `发布/_assets`。

设置页“QIF 图标与文件关联”可以一键把 `.qif` 关联到本程序：写 `HKCU\Software\Classes\.qif` 与 `Quiddre.QIF`（DefaultIcon + shell\open\command），并发 `SHChangeNotify` 让资源管理器立刻换图标；关联前把原有默认值备份在 `.qif` 键的 `QuiddreBackup` 里，“取消关联”时原样还原。全程只动当前用户，不需要管理员权限。

## 目录结构

```
src/
  QuiddreMusic.csproj   工程文件（net48 / UseWPF / 内嵌曲库）
  Program.cs            入口，TLS 与全局异常，radio: / tv: / qif: 命令行
  MainWindow.cs         主壳：布局、播放核心、快捷键、拖放
  MainWindow.Extra.cs   重扫、歌单辅助
  Models.cs             MediaFile / Album / StoreTrack / Playlist / Settings
  Theme.cs              配色、控件模板、矢量图标
  Engine.cs             MediaPlayer 封装
  Ffmpeg.cs             ffmpeg 定位与调用（转封装 / 转码 / 抽字幕）
  Net.cs                多连接分段下载与边下边播
  Tags.cs               ID3v2 / FLAC / WAV 标签与时长
  Library.cs            媒体库扫描与聚合
  Subs.cs               srt / ass 字幕解析
  Store.cs              曲库加载、在线更新、试听缓存、下载
  Qif.cs                QIF 编解码（算术编码 / 调色板 / YCoCg / 内嵌缩略图）
  QifTool.cs            QIF 的界面侧封装：读图、转换、生成 BitmapSource
  QifIcon.cs            QIF 图标释放 + .qif 文件关联（HKCU，可撤销）
  Qum.cs                QUM 工程模型与容器读写、.qum 关联、单实例转发
  ViewScore.cs          简谱页：敲谱、排版、保存与自动备份
  ViewMusic.cs          音乐库三视图
  ViewPhoto.cs          图片墙与查看器（含转 QIF）
  ViewVideo.cs          视频播放界面（也负责显示视频台画面）
  ViewStore.cs          音乐商店
  Radio.cs              网络电台目录 + 视频台目录 + 本机调谐硬件探测
  Live.cs               视频台直播泵（拉 m3u8 分片、本地拼块、双播放器接力）
  ViewRadio.cs          收音机页（电台 / 视频台两个页签）
  ViewPlaylist.cs       歌单
  ViewSettings.cs       设置（文件夹、ffmpeg、QIF 图标与文件关联、关于）
  ViewNowPlaying.cs     正在播放页
  catalog.json          曲库索引（1443 条，构建时内嵌进 EXE）
  app.ico               程序图标
  qif.ico               QIF 格式图标（内嵌，关联时释放）
  qum.ico               QUM 工程图标（内嵌，关联时释放）
```

## 编译

需要 .NET SDK（任意能跑 `dotnet build` 的版本）与 .NET Framework 4.8 引用程序集。

```
cd src
dotnet build -c Release
```

产物：`src/bin/Release/net48/QuiddreMusic.exe`。

## 音乐商店的曲库

曲库索引来自 Incompetech 的机器可读清单（`pieces.json` / `genre.json`），转换成 `catalog.json` 后内嵌进程序；程序也会读取 `%APPDATA%\Quiddre Music\catalog.json`（在线更新后的版本）。

所有曲目为 CC BY 4.0 授权，可免费收听、下载与商用，使用时需署名原作者（Kevin MacLeod）。程序界面每首都标注了作者与许可。

## 版权

© 2026 Quiddre (LZM). All Rights Reserved. 30 年不闭源。

代码以 MIT License 发布，见 LICENSE。
