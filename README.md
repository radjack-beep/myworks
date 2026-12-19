# 世界时钟

一个使用 C# WinForms 编写的 Windows 桌面世界时钟。

## 功能

- 显示本地时间，以及北京、东京、伦敦、纽约、洛杉矶和悉尼时间
- 添加或移除其他城市
- 切换 12 小时制和 24 小时制
- 自动处理 Windows 时区和夏令时规则

## 使用

下载并双击 `世界时钟.exe` 即可启动。程序使用 Windows 自带的 .NET Framework，不需要安装额外依赖。

## 源码

- `WorldClock.cs`：C# WinForms 源码
- `世界时钟.exe`：Windows 可执行程序

可使用 Windows .NET Framework C# 编译器重新生成：

```powershell
csc.exe /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:世界时钟.exe WorldClock.cs
```

