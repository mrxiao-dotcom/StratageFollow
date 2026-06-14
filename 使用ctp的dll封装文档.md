# CTP账户查询模块 - 使用指南

---

## 一、项目引用

复制以下SDK项目到你的解决方案：

```
你的解决方案/
├── Ctp.Sdk.Data/          ← 从 SDK/src/ 复制
├── Ctp.Sdk.Trade/         ← 从 SDK/src/ 复制
├── Trade.Client.Core/      ← 从 SDK/src/ 复制
└── CtpTradeInterop/       ← 从 SDK/CtpInterop/ 复制
```

---

## 二、NuGet 包依赖

```xml
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
```

---

## 三、using 引用

```csharp
using Trade.Client.Core;
using Trade.Client.Core.Settings;
using Trade.Client.Core.Enums;
using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Enums;
```

---

## 四、账户配置模型

从 `FutureMaster/Models/CTPAccountConfig.cs` 复制，或创建简化版：

```csharp
public class CTPAccountConfig
{
    public string BrokerId { get; set; } = "9999";
    public string UserId { get; set; } = "";
    public string Password { get; set; } = "";
    public string TradeFrontAddress { get; set; } = "tcp://180.168.146.187:10201";
    public string AppId { get; set; } = "simnow_client_test";
    public string AuthCode { get; set; } = "0000000000000000";

    // 是否忽略认证（SimNow模拟盘可设为true）
    public bool IgnoreAuth => string.IsNullOrEmpty(AuthCode);

    // 是否为融航版本（根据BrokerId判断）
    public bool IsRohonRealVersion =>
        !string.IsNullOrEmpty(BrokerId) &&
        BrokerId.Contains("RohonReal", StringComparison.OrdinalIgnoreCase);
}
```

---

## 五、核心服务类代码

创建一个 `CTPTradingService.cs`：

```csharp
using System;
using System.IO;
using Trade.Client.Core;
using Trade.Client.Core.Settings;
using Trade.Client.Core.Enums;
using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Enums;

public class CTPTradingService : IDisposable
{
    private ITradeClient? _tradeClient;
    private ILogger<TradeClient>? _logger;
    private bool _isLoggedIn = false;

    // ========== 事件定义 ==========

    public event EventHandler<string>? LogReceived;
    public event EventHandler? LoginSuccess;
    public event EventHandler? LoginFailed;
    public event EventHandler<TradingAccountField>? TradingAccountReceived;

    public bool IsLoggedIn => _isLoggedIn;

    // ========== 连接服务器 ==========

    public void Connect(CTPAccountConfig config)
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var flowPath = Path.Combine(baseDir, "flow_trader");

        if (!Directory.Exists(flowPath))
            Directory.CreateDirectory(flowPath);

        // 创建Logger
        _logger = new SimpleLogger<TradeClient>(msg =>
        {
            Console.WriteLine($"[SDK] {msg}");
        });

        // 自动选择版本
        var tradeVersion = config.IsRohonRealVersion
            ? TradeVersion.RohonReal
            : TradeVersion.Standard;

        // 配置客户端
        var clientSetting = new ClientSetting
        {
            FrontAddress = config.TradeFrontAddress,
            BrokerId = config.BrokerId,
            UserId = config.UserId,
            Password = config.Password,
            AppId = config.AppId ?? "",
            AuthCode = config.AuthCode ?? "",
            UserProductInfo = "YourAppName",
            TradeVersion = tradeVersion,
            IgnoreAuth = config.IgnoreAuth
        };

        // 创建交易客户端
        _tradeClient = new TradeClient(clientSetting, _logger);

        // 订阅登录成功事件
        _tradeClient.ClientContext.OnLoginSuccess += (loginInfo) =>
        {
            _isLoggedIn = true;
            Log("✓ 登录成功");
            LoginSuccess?.Invoke(this, EventArgs.Empty);
        };

        // 订阅登录失败事件
        _tradeClient.ClientContext.OnLoginFail += (rspInfo) =>
        {
            _isLoggedIn = false;
            Log($"✗ 登录失败: {rspInfo.ErrorId} - {rspInfo.ErrorMsg}");
            LoginFailed?.Invoke(this, EventArgs.Empty);
        };

        // 订阅资金账户查询回调
        _tradeClient.ClientContext.OnRspQryTradingAccount += OnRspQryTradingAccount;

        // 启动连接
        _tradeClient.Start();
    }

    // ========== 资金账户查询回调 ==========

    private void OnRspQryTradingAccount(
        ITradeApi api,
        TradingAccountField tradingAccount,
        CThostFtdcRspInfoField rspInfo,
        int requestId,
        bool isLast)
    {
        if (tradingAccount != null)
        {
            Log($"账户信息: 可用={tradingAccount.Available}, " +
                $"保证金={tradingAccount.CurrMargin}, " +
                $"平仓盈亏={tradingAccount.CloseProfit}");

            TradingAccountReceived?.Invoke(this, tradingAccount);
        }

        if (isLast)
        {
            Log("资金账户查询完成");
        }
    }

    // ========== 查询方法 ==========

    public void QueryTradingAccount()
    {
        if (!_isLoggedIn)
        {
            Log("请先登录");
            return;
        }

        // 查询资金账户
        _tradeClient?.ReqQryTradingAccount(new QryTradingAccountField());
    }

    // ========== 断开连接 ==========

    public void Disconnect()
    {
        _tradeClient?.Stop();
        _isLoggedIn = false;
    }

    public void Dispose()
    {
        Disconnect();
        _tradeClient = null;
    }

    private void Log(string message)
    {
        LogReceived?.Invoke(this, message);
    }
}
```

---

## 六、Logger 实现（简化版）

```csharp
using Microsoft.Extensions.Logging;

public class SimpleLogger<T> : ILogger<T>
{
    private readonly Action<string> _logAction;

    public SimpleLogger(Action<string> logAction)
    {
        _logAction = logAction;
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        _logAction?.Invoke(formatter(state, exception));
    }
}
```

---

## 七、使用示例

```csharp
// 创建服务实例
var tradingService = new CTPTradingService();

// 订阅事件
tradingService.LoginSuccess += (s, e) =>
{
    Console.WriteLine("登录成功，开始查询账户...");
    tradingService.QueryTradingAccount();
};

tradingService.TradingAccountReceived += (s, account) =>
{
    Console.WriteLine($"=== 账户信息 ===");
    Console.WriteLine($"可用资金: {account.Available:F2}");
    Console.WriteLine($"保证金: {account.CurrMargin:F2}");
    Console.WriteLine($"持仓盈亏: {account.PositionProfit:F2}");
    Console.WriteLine($"平仓盈亏: {account.CloseProfit:F2}");
    Console.WriteLine($"手续费: {account.Commission:F2}");
    Console.WriteLine($"账户权益: {account.Balance:F2}");
};

// 配置账户
var config = new CTPAccountConfig
{
    BrokerId = "9999",
    UserId = "你的SimNow账号",
    Password = "你的密码",
    TradeFrontAddress = "tcp://180.168.146.187:10201",
    AppId = "simnow_client_test",
    AuthCode = "0000000000000000",
    IgnoreAuth = true  // SimNow不需要认证
};

// 连接
tradingService.Connect(config);

// 等待查询完成后断开
Console.ReadLine();
tradingService.Disconnect();
```

---

## 八、TradingAccountField 主要字段

| 字段 | 说明 |
|------|------|
| `AccountID` | 资金账户 |
| `Available` | 可用资金 |
| `Balance` | 账户权益 |
| `CurrMargin` | 当前保证金 |
| `CloseProfit` | 平仓盈亏 |
| `PositionProfit` | 持仓盈亏 |
| `Commission` | 手续费 |
| `PreBalance` | 上日结存 |
| `Deposit` | 入金金额 |
| `Withdraw` | 出金金额 |

---

## 九、Native DLL 部署

运行目录需要包含以下 DLL：

| DLL 文件 | 说明 |
|----------|------|
| `thosttraderapi_se.dll` | 交易API（标准版） |
| `thosttraderapi_se_rohonreal.dll` | 交易API（融航版，如需要） |
| `CtpTradeInterop.dll` | C++/CLI互操作层 |

这些DLL由SDK的 `runtimes/win-x64/native/` 自动复制。

---

## 十、SDK项目结构说明

### Ctp.Sdk.Data（数据结构层）

包含CTP所有的数据结构和枚举：

```
Ctp.Sdk.Data/
├── Fields/           ← C# 数据字段类
│   ├── TradingAccountField.cs      ← 资金账户
│   ├── QryTradingAccountField.cs  ← 查询资金账户请求
│   ├── OrderField.cs               ← 报单
│   ├── TradeField.cs               ← 成交
│   └── ...
├── Structs/          ← C++ 结构体映射
├── Enums/            ← 枚举类型
│   ├── DirectionType.cs            ← 买卖方向
│   ├── OffsetFlagType.cs           ← 开平标志
│   ├── OrderStatusType.cs          ← 报单状态
│   └── ...
└── Ctp.Sdk.Data.csproj
```

### Ctp.Sdk.Trade（交易API层）

封装CTP交易API：

```
Ctp.Sdk.Trade/
├── ITradeApi.cs          ← 交易API接口
├── CThostFtdcTraderApi.cs ← CTP原生API包装
└── Ctp.Sdk.Trade.csproj
```

### Trade.Client.Core（核心业务层）

核心交易客户端实现：

```
Trade.Client.Core/
├── TradeClient.cs              ← 主客户端类
├── TradeClientCore.cs          ← 核心实现
├── ClientContext.cs            ← 客户端上下文
├── Settings/
│   └── ClientSetting.cs       ← 客户端配置
├── Processors/                 ← 响应处理器
│   ├── Accounts/
│   │   ├── QryTradingAccountProcessor.cs   ← 资金账户查询
│   │   └── TradingAccountPasswordUpdateProcessor.cs
│   ├── Orders/
│   │   ├── OrderInsertProcessor.cs       ← 报单录入
│   │   ├── OrderActionProcessor.cs        ← 报单操作
│   │   └── QryOrderProcessor.cs          ← 报单查询
│   ├── Positions/
│   │   └── QryInvestorPositionProcessor.cs ← 持仓查询
│   └── ...
└── Trade.Client.Core.csproj
```

---

## 十一、其他常用查询方法

除了资金账户查询，SDK还提供以下常用查询：

```csharp
// 查询持仓
_tradeClient.ReqQryInvestorPosition(new QryInvestorPositionField());

// 查询报单
_tradeClient.ReqQryOrder(new QryOrderField());

// 查询成交
_tradeClient.ReqQryTrade(new QryTradeField());

// 查询合约
_tradeClient.ReqQryInstrument(new QryInstrumentField());

// 查询投资者信息
_tradeClient.ReqQryInvestor(new QryInvestorField());
```

---

## 十二、完整文件清单

如需复制到其他项目，以下是必须的文件：

### SDK核心文件

| 源路径 | 说明 |
|--------|------|
| `SDK/src/Ctp.Sdk.Data/` | 整个目录 |
| `SDK/src/Ctp.Sdk.Trade/` | 整个目录 |
| `SDK/src/Trade.Client.Core/` | 整个目录 |
| `SDK/CtpInterop/CtpTradeInterop/` | C++/CLI交易互操作 |
| `SDK/sdk.props` | 构建属性 |

### 应用程序层文件

| 源路径 | 说明 |
|--------|------|
| `FutureMaster/Models/CTPAccountConfig.cs` | 账户配置模型 |
| `FutureMaster/Models/CTPAccountProfiles.cs` | 多账户管理 |

### 运行时文件

| 路径 | 说明 |
|------|------|
| `runtimes/win-x64/native/thosttraderapi_se.dll` | 交易API |
| `runtimes/win-x64/native/CtpTradeInterop.dll` | 互操作层 |
