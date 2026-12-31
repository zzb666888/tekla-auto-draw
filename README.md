# Tekla 自动编号与批量出图 tekla-auto-draw

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/zzb666888/tekla-auto-draw?style=social)](https://github.com/zzb666888/tekla-auto-draw/stargazers)
[![GitHub issues](https://img.shields.io/github/issues/zzb666888/tekla-auto-draw)](https://github.com/zzb666888/tekla-auto-draw/issues)

通用 Tekla Structures 自动编号与批量创建构件图/零件图工具（兼容 Tekla 19.1 / 2024）：
连接正在运行的 Tekla 模型，选中全部零件，触发自动编号宏，并批量创建构件加工图与零件下料图，
最后统计各类图纸张数。

## 编译

需要 .NET Framework 4.x 的 csc.exe，并引用本机 Tekla 安装目录下的
`Tekla.Structures.dll`、`Tekla.Structures.Model.dll`、`Tekla.Structures.Drawing.dll`：

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:exe /out:TeklaAutoNumberAndDraw.exe ^
  /r:"<TeklaBin>\Tekla.Structures.dll" /r:"<TeklaBin>\Tekla.Structures.Model.dll" /r:"<TeklaBin>\Tekla.Structures.Drawing.dll" ^
  TeklaAutoNumberAndDraw.cs
```

运行时按以下顺序查找 Tekla 程序集目录：环境变量 `TEKLA_BIN_DIR`、
`C:\TeklaStructures\2024.0\bin`、`C:\Program Files\Tekla Structures\19.1\nt\bin\plugins`。
安装路径不同请设置 `TEKLA_BIN_DIR` 指向你的 Tekla bin 目录。

## 使用

1. 打开 Tekla Structures 并载入目标模型。
2. 运行 `TeklaAutoNumberAndDraw.exe`。
3. 程序自动编号并批量出图，完成后在控制台输出构件图/零件图/布置图张数。

## License

MIT


## 反馈与贡献
- 试用中遇到问题：欢迎提 Issue，请附输入示例、期望结果和实际结果（注意打码客户/项目信息）。
- 想要新功能：提 Issue 说明使用场景；有代码改进欢迎 PR。
- 如果这个工具帮到了你，欢迎 Star 让更多同行看到。
