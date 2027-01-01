# C语言本地评测系统

Windows 上的 C 语言期末模拟练习程序，使用 C# 和 Windows Forms 编写。内置 2 道阅读题、2 道改错题和 4 道编程题。阅读题和改错题每题 10 分，编程题每题 15 分，共 8 题、100 分。

![阅读题](preview.png)

## 开始练习

1. 下载项目并解压到可写目录，双击 C语言本地评测系统.exe。
2. 阅读题直接填写程序输出。改错题和编程题会自动用 Dev-C++ 打开对应的 .c 文件。
3. 在 Dev-C++ 中按 Ctrl + S 保存，再回到评测系统 提交评测。

答题记录保存在程序旁的 ExamA 文件夹中，默认不会提交到 Git。每题全部正确得分，每个测试点限时 2 秒。编程题忽略多余空白，改错题还会检查是否改动了未标记行。

## 环境和编译

适用于 64 位 Windows，需安装 .NET Framework 4.5 或更高版本和带 MinGW64 的 Dev-C++。默认使用 D:\Program Files (x86)\Dev-Cpp 下的 devcpp.exe 和 MinGW64\bin\gcc.exe，编译标准为 C99。

如果安装位置不同，请修改 Judge.cs 中的 Home 常量，然后运行 build.cmd 重新编译。题目和测试数据在 Judge.cs 的 Problems 数组中。

程序会以当前用户权限直接执行提交的代码，没有沙箱隔离。仅用于本地练习，请只运行可信代码。

## 界面预览

![改错题](debug-preview.png)
![编程题](program-preview.png)
