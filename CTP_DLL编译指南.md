# CTP Native DLL 编译指南

## 问题诊断

当前状态：
- ✅ .NET 8 项目可以编译
- ❌ C++ Native DLL 未编译
- ❌ VS 2026 没有安装 C++ Build Tools

错误信息：
```
无法加载 DLL 'CtpInterop' 或其依赖项
```

---

## 解决方案：安装 C++ Build Tools

### 步骤 1：打开 Visual Studio Installer

方法一：从开始菜单搜索 "Visual Studio Installer"
方法二：运行 `C:\Program Files (x86)\Microsoft Visual Studio\Installer\setup.exe`

### 步骤 2：修改 VS 2026

1. 找到 **Visual Studio 2026 Professional**（或你的版本）
2. 点击 **"修改"** 按钮

### 步骤 3：勾选 C++ 工作负载

在 **"工作负载"** 标签中，勾选：

```
☑ 使用 C++ 的桌面开发 (Desktop development with C++)
```

### 步骤 4：确认 C++ 组件

在右侧 **"安装详细信息"** 窗格中，确保以下组件已勾选：

```
☑ MSVC v143 - VS 2026 C++ x64/x86 生成工具
☑ Windows 11 SDK (或最新版本)
☑ C++ ATL (用于 x64 和 x86)
☑ Windows 11 SDK 调试工具
```

### 步骤 5：安装

1. 点击右下角 **"修改"**
2. 等待下载和安装完成（约 5-10 分钟）
3. 重启 Visual Studio

---

## 编译 DLL

安装完成后，双击运行：

```
D:\CSharpProjects\CtpData\BuildCTPDll.bat
```

或者在 Developer Command Prompt 中运行：

```cmd
cd D:\CSharpProjects\CtpData\SDK\CtpInterop
mkdir build
cd build
cmake .. -G "Visual Studio 18 2026" -A x64
cmake --build . --config Release
```

---

## 输出位置

编译成功后，DLL 文件位于：

```
D:\CSharpProjects\CtpData\bin\Debug\net8.0-windows\win-x64\runtimes\win-x64\native\
├── CtpInterop.dll       (交易封装)
├── CtpMdInterop.dll     (行情封装，可选)
└── thosttraderapi_se.dll (CTP API)
```

---

## 验证

运行程序后，在日志中应该看到：

```
[OK] thosttraderapi_se.dll
```

如果仍然报错，请检查：
1. DLL 是否在正确目录
2. 是否为 x64 版本（不是 x86）
3. 依赖的 Visual C++ Runtime 是否安装
