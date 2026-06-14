# CTP 期货开发完整指南

## 目录

- [1. CTP 行情查询包 (CTPMarketData.Core)](#1-ctp-行情查询包)
- [2. CTP 账户交易包 (CTPFuture.Net)](#2-ctp-账户交易包)
- [3. 完整项目示例](#3-完整项目示例)
- [4. 最佳实践](#4-最佳实践)

---

## 1. CTP 行情查询包

### 📦 包名称
**CTPMarketData.Core** (自研行情订阅库)

### 🎯 核心功能
- ✅ 独立的行情订阅服务
- ✅ 线程安全的内存缓存
- ✅ 解决 SWIGTYPE_p_p_char 问题
- ✅ 支持多合约批量订阅
- ✅ 自动过期清理

### 📥 安装

#### 方法1：NuGet（如果已发布）
```bash
dotnet add package CTPMarketData.Core
```

#### 方法2：项目引用（本地开发）
```xml
<ItemGroup>
  <ProjectReference Include="..\CTPMarketData.Core\CTPMarketData.Core.csproj" />
</ItemGroup>
```

### 🔧 基础使用

#### 1.1 创建服务并连接

```csharp
using CTPMarketData.Core;

// 创建行情服务
var mdService = new MarketDataService();

// 订阅日志事件
mdService.LogReceived += (s, e) => 
{
    Console.WriteLine($"[{e.Time:HH:mm:ss}] {e.Message}");
};

// 订阅连接状态变化
mdService.ConnectionStatusChanged += (s, e) => 
{
    Console.WriteLine($"状态: {e.Status} - {e.Message}");
    
    if (e.Status == ConnectionStatus.LoggedIn)
    {
        Console.WriteLine("✓ 行情服务已就绪");
    }
};

// 连接行情服务器
mdService.Connect(
    "tcp://180.168.146.187:10211",  // SimNow 7x24 行情地址
    "9999",                          // BrokerID
    "your_user_id",                  // UserID
    "your_password"                  // Password
);

// 等待登录成功
Thread.Sleep(3000);
```

#### 1.2 订阅行情

```csharp
// 订阅单个合约
mdService.Subscribe("rb2505");

// 订阅多个合约
mdService.Subscribe("rb2505", "au2506", "cu2505");

// 批量订阅
string[] instruments = { "rb2505", "hc2505", "i2505" };
mdService.Subscribe(instruments);
```

#### 1.3 接收实时行情

```csharp
// 订阅行情更新事件
mdService.Cache.MarketDataUpdated += (s, e) =>
{
    var data = e.Data;
    Console.WriteLine($"[{data.UpdateTime}] {data.InstrumentID}: " +
                     $"最新价={data.LastPrice:F2}, " +
                     $"买价={data.BidPrice:F2}, " +
                     $"卖价={data.AskPrice:F2}, " +
                     $"成交量={data.Volume}");
};
```

#### 1.4 查询缓存行情

```csharp
// 获取完整行情数据
var marketData = mdService.Cache.Get("rb2505");
if (marketData != null)
{
    Console.WriteLine($"合约: {marketData.InstrumentID}");
    Console.WriteLine($"最新价: {marketData.LastPrice}");
    Console.WriteLine($"买价: {marketData.BidPrice}");
    Console.WriteLine($"卖价: {marketData.AskPrice}");
    Console.WriteLine($"成交量: {marketData.Volume}");
    Console.WriteLine($"持仓量: {marketData.OpenInterest}");
    Console.WriteLine($"更新时间: {marketData.UpdateTime}");
}

// 仅获取最新价
double? lastPrice = mdService.Cache.GetLastPrice("rb2505");
if (lastPrice.HasValue)
{
    Console.WriteLine($"rb2505 最新价: {lastPrice.Value}");
}

// 检查是否有行情
bool hasData = mdService.Cache.Contains("rb2505");

// 获取所有缓存的行情
var allData = mdService.Cache.GetAll();
foreach (var data in allData)
{
    Console.WriteLine($"{data.InstrumentID}: {data.LastPrice}");
}
```

#### 1.5 取消订阅和清理

```csharp
// 取消订阅
mdService.Unsubscribe("rb2505");

// 清理过期数据（5分钟未更新）
int removed = mdService.Cache.RemoveExpired(300);

// 断开连接
mdService.Disconnect();

// 释放资源
mdService.Dispose();
```

### 🎨 WPF 集成示例

```csharp
public partial class MainWindow : Window
{
    private MarketDataService _mdService;
    
    public MainWindow()
    {
        InitializeComponent();
        InitializeMarketDataService();
    }
    
    private void InitializeMarketDataService()
    {
        _mdService = new MarketDataService();
        
        // 日志输出到UI（跨线程）
        _mdService.LogReceived += (s, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                TxtLog.AppendText($"{e.Message}\n");
                TxtLog.ScrollToEnd();
            });
        };
        
        // 行情更新到UI
        _mdService.Cache.MarketDataUpdated += (s, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                UpdatePriceDisplay(e.Data);
            });
        };
    }
    
    private void BtnConnect_Click(object sender, RoutedEventArgs e)
    {
        Task.Run(() =>
        {
            _mdService.Connect(
                TxtMdFrontAddress.Text,
                TxtBrokerID.Text,
                TxtUserID.Text,
                TxtPassword.Password
            );
        });
    }
    
    private void BtnSubscribe_Click(object sender, RoutedEventArgs e)
    {
        var instruments = TxtInstruments.Text.Split(',')
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrEmpty(x))
            .ToArray();
            
        _mdService.Subscribe(instruments);
    }
    
    private void UpdatePriceDisplay(CachedMarketData data)
    {
        // 更新持仓列表中的最新价
        var positionItem = _positionItems.FirstOrDefault(
            p => p.InstrumentID == data.InstrumentID);
        
        if (positionItem != null)
        {
            positionItem.LastPrice = data.LastPrice;
            // 重新计算浮盈
            CalculateProfit(positionItem);
        }
    }
    
    protected override void OnClosed(EventArgs e)
    {
        _mdService?.Dispose();
        base.OnClosed(e);
    }
}
```

### 📊 CTPMarketData.Core API 参考

#### MarketDataService 类

| 方法 | 说明 |
|------|------|
| `Connect(frontAddress, brokerID, userID, password, flowPath?)` | 连接行情服务器 |
| `Disconnect()` | 断开连接 |
| `Subscribe(params string[] instruments)` | 订阅行情 |
| `Unsubscribe(params string[] instruments)` | 取消订阅 |
| `Dispose()` | 释放资源 |

| 属性 | 说明 |
|------|------|
| `Cache` | 行情缓存对象 |

| 事件 | 说明 |
|------|------|
| `LogReceived` | 日志消息 |
| `ConnectionStatusChanged` | 连接状态变化 |

#### MarketDataCache 类

| 方法 | 说明 |
|------|------|
| `Get(instrumentID)` | 获取完整行情数据 |
| `GetLastPrice(instrumentID)` | 仅获取最新价 |
| `GetAll()` | 获取所有缓存 |
| `Contains(instrumentID)` | 检查是否存在 |
| `RemoveExpired(seconds)` | 清理过期数据 |

| 事件 | 说明 |
|------|------|
| `MarketDataUpdated` | 行情更新 |

---

## 2. CTP 账户交易包

### 📦 包名称
**CTPFuture.Net** (官方 .NET 封装)

### 🎯 核心功能
- ✅ 交易账户连接和认证
- ✅ 资金账户查询
- ✅ 持仓查询
- ✅ 合约信息查询
- ✅ 报单和成交查询
- ✅ 下单、撤单功能

### 📥 安装

```bash
dotnet add package CTPFuture.Net --version 6.3.15.5
```

或在 `.csproj` 中添加：
```xml
<ItemGroup>
  <PackageReference Include="CTPFuture.Net" Version="6.3.15.5" />
</ItemGroup>
```

### 🔧 基础使用

#### 2.1 创建 TraderSpi 回调类

```csharp
using CtpFuture.Net;

public class MyTraderSpi : CThostFtdcTraderSpi
{
    private CThostFtdcTraderApi _api;
    private string _brokerID;
    private string _userID;
    private string _password;
    
    public event EventHandler? LoginSuccess;
    public event EventHandler<string>? LogReceived;
    
    public void SetApi(CThostFtdcTraderApi api)
    {
        _api = api;
    }
    
    public void SetLoginInfo(string brokerID, string userID, string password)
    {
        _brokerID = brokerID;
        _userID = userID;
        _password = password;
    }
    
    // 前置连接成功
    public override void OnFrontConnected()
    {
        Log("✓ 前置连接成功");
        
        // 等待初始化
        Thread.Sleep(1000);
        
        // 发送认证请求
        var req = new CThostFtdcReqAuthenticateField
        {
            BrokerID = _brokerID,
            UserID = _userID,
            AppID = "simnow_client_test",
            AuthCode = "0000000000000000",
            UserProductInfo = "CTPApp"
        };
        
        _api?.ReqAuthenticate(req, 0);
        Log("→ 发送认证请求");
    }
    
    // 认证响应
    public override void OnRspAuthenticate(
        CThostFtdcRspAuthenticateField? pRspAuthenticateField,
        CThostFtdcRspInfoField? pRspInfo,
        int nRequestID,
        bool bIsLast)
    {
        if (pRspInfo == null || pRspInfo.ErrorID == 0)
        {
            Log("✓ 认证成功");
            
            // 发送登录请求
            var req = new CThostFtdcReqUserLoginField
            {
                BrokerID = _brokerID,
                UserID = _userID,
                Password = _password
            };
            
            _api?.ReqUserLogin(req, 0);
            Log("→ 发送登录请求");
        }
        else
        {
            Log($"✗ 认证失败: ErrorID={pRspInfo.ErrorID}, ErrorMsg={pRspInfo.ErrorMsg}");
        }
    }
    
    // 登录响应
    public override void OnRspUserLogin(
        CThostFtdcRspUserLoginField? pRspUserLogin,
        CThostFtdcRspInfoField? pRspInfo,
        int nRequestID,
        bool bIsLast)
    {
        if (pRspInfo == null || pRspInfo.ErrorID == 0)
        {
            Log("✓ 登录成功");
            LoginSuccess?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Log($"✗ 登录失败: ErrorID={pRspInfo.ErrorID}, ErrorMsg={pRspInfo.ErrorMsg}");
        }
    }
    
    // 前置断开
    public override void OnFrontDisconnected(int nReason)
    {
        Log($"✗ 前置连接断开, 原因: {nReason}");
    }
    
    private void Log(string message)
    {
        LogReceived?.Invoke(this, message);
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
    }
}
```

#### 2.2 连接和登录

```csharp
using CtpFuture.Net;

class TradingClient
{
    private CThostFtdcTraderApi? _traderApi;
    private MyTraderSpi? _traderSpi;
    private bool _isLoggedIn = false;
    
    public void Connect(string frontAddress, string brokerID, string userID, string password)
    {
        // 创建流路径
        var flowPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "flow");
        if (!Directory.Exists(flowPath))
        {
            Directory.CreateDirectory(flowPath);
        }
        
        // 创建 TraderApi
        _traderApi = CThostFtdcTraderApi.CreateFtdcTraderApi(flowPath);
        Console.WriteLine("✓ 创建交易API实例");
        
        // 创建 TraderSpi
        _traderSpi = new MyTraderSpi();
        _traderSpi.SetApi(_traderApi);
        _traderSpi.SetLoginInfo(brokerID, userID, password);
        
        // 订阅登录成功事件
        _traderSpi.LoginSuccess += (s, e) =>
        {
            _isLoggedIn = true;
            Console.WriteLine("可以开始交易操作了！");
        };
        
        // 注册 Spi
        _traderApi.RegisterSpi(_traderSpi);
        Console.WriteLine("✓ 注册交易SPI回调");
        
        // 订阅私有流和公有流
        _traderApi.SubscribePrivateTopic(THOST_TE_RESUME_TYPE.THOST_TERT_QUICK);
        _traderApi.SubscribePublicTopic(THOST_TE_RESUME_TYPE.THOST_TERT_QUICK);
        
        // 注册前置
        _traderApi.RegisterFront(frontAddress);
        Console.WriteLine($"✓ 注册交易前置: {frontAddress}");
        
        // 初始化
        _traderApi.Init();
        Console.WriteLine("→ 正在连接交易服务器...");
    }
    
    public void Disconnect()
    {
        _traderApi?.Release();
        _isLoggedIn = false;
    }
}
```

#### 2.3 查询资金账户

```csharp
// 在 MyTraderSpi 中添加查询方法
public void QueryTradingAccount()
{
    if (_api == null) return;
    
    var req = new CThostFtdcQryTradingAccountField
    {
        BrokerID = _brokerID,
        InvestorID = _userID
    };
    
    _api.ReqQryTradingAccount(req, 0);
    Log("→ 发送资金账户查询请求");
}

// 添加查询响应回调
public override void OnRspQryTradingAccount(
    CThostFtdcTradingAccountField? pTradingAccount,
    CThostFtdcRspInfoField? pRspInfo,
    int nRequestID,
    bool bIsLast)
{
    if (pRspInfo != null && pRspInfo.ErrorID != 0)
    {
        Log($"✗ 查询资金账户失败: {pRspInfo.ErrorMsg}");
        return;
    }
    
    if (pTradingAccount != null)
    {
        Log("━━━━━━━━━━ 资金账户信息 ━━━━━━━━━━");
        Log($"  账户ID: {pTradingAccount.AccountID}");
        Log($"  可用资金: {pTradingAccount.Available:F2}");
        Log($"  当前权益: {pTradingAccount.Balance:F2}");
        Log($"  持仓盈亏: {pTradingAccount.PositionProfit:F2}");
        Log($"  平仓盈亏: {pTradingAccount.CloseProfit:F2}");
        Log($"  占用保证金: {pTradingAccount.CurrMargin:F2}");
        Log($"  手续费: {pTradingAccount.Commission:F2}");
        Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━");
    }
}
```

#### 2.4 查询持仓

```csharp
// 在 MyTraderSpi 中添加
public event EventHandler<CThostFtdcInvestorPositionField>? PositionReceived;

public void QueryInvestorPosition()
{
    if (_api == null) return;
    
    var req = new CThostFtdcQryInvestorPositionField
    {
        BrokerID = _brokerID,
        InvestorID = _userID
    };
    
    _api.ReqQryInvestorPosition(req, 0);
    Log("→ 发送持仓查询请求");
}

public override void OnRspQryInvestorPosition(
    CThostFtdcInvestorPositionField? pInvestorPosition,
    CThostFtdcRspInfoField? pRspInfo,
    int nRequestID,
    bool bIsLast)
{
    if (pRspInfo != null && pRspInfo.ErrorID != 0)
    {
        Log($"✗ 查询持仓失败: {pRspInfo.ErrorMsg}");
        return;
    }
    
    if (pInvestorPosition != null)
    {
        // 深拷贝持仓数据（重要！）
        var positionData = new PositionData
        {
            InstrumentID = pInvestorPosition.InstrumentID ?? "",
            PosiDirection = pInvestorPosition.PosiDirection,
            Position = pInvestorPosition.Position,
            TodayPosition = pInvestorPosition.TodayPosition,
            YdPosition = pInvestorPosition.YdPosition,
            OpenCost = pInvestorPosition.OpenCost,
            PositionCost = pInvestorPosition.PositionCost,
            PositionProfit = pInvestorPosition.PositionProfit,
            UseMargin = pInvestorPosition.UseMargin,
            SettlementPrice = pInvestorPosition.SettlementPrice
        };
        
        Log($"📊 持仓: {positionData.InstrumentID} " +
            $"方向:{(positionData.PosiDirection == '2' ? "多" : "空")} " +
            $"数量:{positionData.Position}");
        
        PositionReceived?.Invoke(this, pInvestorPosition);
    }
    
    if (bIsLast)
    {
        Log("→ 持仓查询完成");
    }
}

// 持仓数据类（C# 原生对象，避免 C++ 对象生命周期问题）
public class PositionData
{
    public string InstrumentID { get; set; } = "";
    public char PosiDirection { get; set; }
    public int Position { get; set; }
    public int TodayPosition { get; set; }
    public int YdPosition { get; set; }
    public double OpenCost { get; set; }
    public double PositionCost { get; set; }
    public double PositionProfit { get; set; }
    public double UseMargin { get; set; }
    public double SettlementPrice { get; set; }
}
```

#### 2.5 查询合约信息

```csharp
public event EventHandler<CThostFtdcInstrumentField>? InstrumentReceived;

public void QueryInstrument(string? instrumentID = null)
{
    if (_api == null) return;
    
    var req = new CThostFtdcQryInstrumentField
    {
        InstrumentID = instrumentID ?? ""
    };
    
    _api.ReqQryInstrument(req, 0);
    Log($"→ 发送合约查询请求: {instrumentID ?? "全部"}");
}

public override void OnRspQryInstrument(
    CThostFtdcInstrumentField? pInstrument,
    CThostFtdcRspInfoField? pRspInfo,
    int nRequestID,
    bool bIsLast)
{
    if (pRspInfo != null && pRspInfo.ErrorID != 0)
    {
        Log($"✗ 查询合约失败: {pRspInfo.ErrorMsg}");
        return;
    }
    
    if (pInstrument != null)
    {
        InstrumentReceived?.Invoke(this, pInstrument);
        
        // 打印合约信息
        Log($"合约: {pInstrument.InstrumentID}");
        Log($"  名称: {pInstrument.InstrumentName}");
        Log($"  交易所: {pInstrument.ExchangeID}");
        Log($"  乘数: {pInstrument.VolumeMultiple}");
        Log($"  最小变动价位: {pInstrument.PriceTick}");
        
        // 期权特有字段
        if (pInstrument.ProductClass == '1')  // 期权
        {
            Log($"  期权类型: {(pInstrument.OptionsType == '1' ? "看涨" : "看跌")}");
            Log($"  行权价: {pInstrument.StrikePrice}");
            Log($"  标的合约: {pInstrument.UnderlyingInstrID}");
        }
    }
    
    if (bIsLast)
    {
        Log("→ 合约查询完成");
    }
}
```

### 📊 CTPFuture.Net API 参考

#### TraderApi 主要方法

| 方法 | 说明 |
|------|------|
| `CreateFtdcTraderApi(flowPath)` | 创建API实例 |
| `RegisterSpi(spi)` | 注册回调 |
| `RegisterFront(frontAddress)` | 注册前置 |
| `Init()` | 初始化连接 |
| `ReqAuthenticate(req, requestID)` | 认证 |
| `ReqUserLogin(req, requestID)` | 登录 |
| `ReqQryTradingAccount(req, requestID)` | 查询资金 |
| `ReqQryInvestorPosition(req, requestID)` | 查询持仓 |
| `ReqQryInstrument(req, requestID)` | 查询合约 |
| `ReqOrderInsert(req, requestID)` | 报单 |
| `ReqOrderAction(req, requestID)` | 撤单 |
| `Release()` | 释放资源 |

#### TraderSpi 主要回调

| 回调 | 说明 |
|------|------|
| `OnFrontConnected()` | 前置连接成功 |
| `OnFrontDisconnected(nReason)` | 前置断开 |
| `OnRspAuthenticate(...)` | 认证响应 |
| `OnRspUserLogin(...)` | 登录响应 |
| `OnRspQryTradingAccount(...)` | 资金查询响应 |
| `OnRspQryInvestorPosition(...)` | 持仓查询响应 |
| `OnRspQryInstrument(...)` | 合约查询响应 |
| `OnRspOrderInsert(...)` | 报单响应 |
| `OnRtnOrder(...)` | 报单回报 |
| `OnRtnTrade(...)` | 成交回报 |

---

## 3. 完整项目示例

### 3.1 同时使用行情和交易

```csharp
using CtpFuture.Net;
using CTPMarketData.Core;

class CTPTradingSystem
{
    // 交易服务
    private CThostFtdcTraderApi? _traderApi;
    private MyTraderSpi? _traderSpi;
    
    // 行情服务
    private MarketDataService _mdService;
    
    // 持仓列表
    private List<PositionData> _positions = new List<PositionData>();
    
    public void Start()
    {
        // 1. 初始化交易服务
        InitTraderService();
        
        // 2. 初始化行情服务
        InitMarketDataService();
        
        // 3. 等待交易服务登录成功
        _traderSpi.LoginSuccess += (s, e) =>
        {
            Console.WriteLine("交易服务就绪");
            
            // 查询持仓
            Thread.Sleep(1000);
            _traderSpi.QueryInvestorPosition();
        };
        
        // 4. 持仓查询完成后订阅行情
        _traderSpi.PositionReceived += (s, position) =>
        {
            var posData = new PositionData
            {
                InstrumentID = position.InstrumentID ?? "",
                PosiDirection = position.PosiDirection,
                Position = position.Position,
                // ... 其他字段
            };
            
            _positions.Add(posData);
        };
        
        // 等待持仓查询完成，然后订阅行情
        Task.Delay(5000).ContinueWith(_ =>
        {
            if (_positions.Count > 0)
            {
                var instruments = _positions
                    .Select(p => p.InstrumentID)
                    .Distinct()
                    .ToArray();
                    
                _mdService.Subscribe(instruments);
                Console.WriteLine($"已订阅 {instruments.Length} 个合约的行情");
            }
        });
        
        // 5. 接收行情并计算浮盈
        _mdService.Cache.MarketDataUpdated += (s, e) =>
        {
            UpdatePositionProfit(e.Data);
        };
    }
    
    private void InitTraderService()
    {
        var flowPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "flow");
        Directory.CreateDirectory(flowPath);
        
        _traderApi = CThostFtdcTraderApi.CreateFtdcTraderApi(flowPath);
        _traderSpi = new MyTraderSpi();
        _traderSpi.SetApi(_traderApi);
        _traderSpi.SetLoginInfo("9999", "your_user_id", "your_password");
        
        _traderApi.RegisterSpi(_traderSpi);
        _traderApi.SubscribePrivateTopic(THOST_TE_RESUME_TYPE.THOST_TERT_QUICK);
        _traderApi.SubscribePublicTopic(THOST_TE_RESUME_TYPE.THOST_TERT_QUICK);
        _traderApi.RegisterFront("tcp://180.168.146.187:10131");
        _traderApi.Init();
    }
    
    private void InitMarketDataService()
    {
        _mdService = new MarketDataService();
        
        _mdService.LogReceived += (s, e) =>
        {
            Console.WriteLine($"[行情] {e.Message}");
        };
        
        // 将交易前置地址转换为行情地址
        var mdFrontAddress = "tcp://180.168.146.187:10211";
        
        _mdService.Connect(
            mdFrontAddress,
            "9999",
            "your_user_id",
            "your_password"
        );
    }
    
    private void UpdatePositionProfit(CachedMarketData marketData)
    {
        var position = _positions.FirstOrDefault(
            p => p.InstrumentID == marketData.InstrumentID);
        
        if (position == null) return;
        
        // 计算浮盈
        double openPrice = position.OpenCost / position.Position; // 简化计算
        double priceDiff = position.PosiDirection == '2' 
            ? (marketData.LastPrice - openPrice)  // 多头
            : (openPrice - marketData.LastPrice); // 空头
            
        double profit = priceDiff * position.Position * 10; // 假设乘数为10
        
        Console.WriteLine($"{position.InstrumentID} " +
                         $"最新价:{marketData.LastPrice:F2} " +
                         $"浮盈:{profit:F2}");
    }
    
    public void Stop()
    {
        _mdService?.Dispose();
        _traderApi?.Release();
    }
}

// 使用
var system = new CTPTradingSystem();
system.Start();
Console.WriteLine("系统运行中，按任意键退出...");
Console.ReadKey();
system.Stop();
```

### 3.2 WPF 完整示例

请参考主程序 `MainWindow.xaml.cs` 的实现，它包含了：
- 交易服务初始化
- 行情服务初始化
- 资金账户查询
- 持仓查询
- 合约查询
- 行情订阅
- 浮盈计算
- UI更新

---

## 4. 最佳实践

### 4.1 初始化顺序

```
1. 交易服务连接 → 认证 → 登录
2. 行情服务连接 → 登录
3. 查询持仓
4. 查询合约信息
5. 订阅持仓合约行情
6. 开始实时监控
```

### 4.2 查询频率限制

CTP API 有查询频率限制（通常每秒1次）：

```csharp
// 查询间隔控制
private DateTime _lastQueryTime = DateTime.MinValue;

public void QueryWithLimit(Action queryAction)
{
    var elapsed = (DateTime.Now - _lastQueryTime).TotalSeconds;
    if (elapsed < 1.0)
    {
        Thread.Sleep((int)((1.0 - elapsed) * 1000));
    }
    
    queryAction();
    _lastQueryTime = DateTime.Now;
}
```

### 4.3 跨线程UI更新

```csharp
// WPF
Dispatcher.Invoke(() =>
{
    // UI 更新代码
});

// WinForms
this.Invoke(new Action(() =>
{
    // UI 更新代码
}));
```

### 4.4 数据深拷贝

CTP 返回的对象是 C++ 对象，生命周期不受 .NET 管理，必须深拷贝：

```csharp
// ❌ 错误：直接保存引用
_positions.Add(pInvestorPosition);  // 数据会丢失！

// ✅ 正确：深拷贝到 C# 对象
var posData = new PositionData
{
    InstrumentID = pInvestorPosition.InstrumentID ?? "",
    Position = pInvestorPosition.Position,
    // ... 复制所有需要的字段
};
_positions.Add(posData);
```

### 4.5 错误处理

```csharp
public override void OnRspQryTradingAccount(
    CThostFtdcTradingAccountField? pTradingAccount,
    CThostFtdcRspInfoField? pRspInfo,
    int nRequestID,
    bool bIsLast)
{
    // 1. 检查错误
    if (pRspInfo != null && pRspInfo.ErrorID != 0)
    {
        Log($"查询失败: {pRspInfo.ErrorMsg}");
        return;
    }
    
    // 2. 检查数据是否为空
    if (pTradingAccount == null)
    {
        Log("未返回数据");
        return;
    }
    
    // 3. 处理数据
    ProcessTradingAccount(pTradingAccount);
}
```

### 4.6 配置管理

```csharp
// 配置类
public class CTPConfig
{
    // 交易前置
    public string TradeFrontAddress { get; set; } = "tcp://180.168.146.187:10131";
    
    // 行情前置
    public string MdFrontAddress { get; set; } = "tcp://180.168.146.187:10211";
    
    public string BrokerID { get; set; } = "9999";
    public string UserID { get; set; } = "";
    public string Password { get; set; } = "";
    public string AppID { get; set; } = "simnow_client_test";
    public string AuthCode { get; set; } = "0000000000000000";
    
    // 保存到文件
    public void Save(string path)
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        File.WriteAllText(path, json);
    }
    
    // 从文件加载
    public static CTPConfig Load(string path)
    {
        if (!File.Exists(path))
            return new CTPConfig();
            
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<CTPConfig>(json) ?? new CTPConfig();
    }
}
```

### 4.7 日志管理

```csharp
public class Logger
{
    private static readonly object _lock = new object();
    private static string _logFile = "ctp.log";
    
    public static void Log(string message, string level = "INFO")
    {
        var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";
        
        // 输出到控制台
        Console.WriteLine(logMessage);
        
        // 写入文件
        lock (_lock)
        {
            File.AppendAllText(_logFile, logMessage + Environment.NewLine);
        }
    }
    
    public static void Info(string message) => Log(message, "INFO");
    public static void Error(string message) => Log(message, "ERROR");
    public static void Debug(string message) => Log(message, "DEBUG");
}
```

---

## 📚 参考资源

### SimNow 服务器地址

| 服务 | 电信 | 移动（7x24） |
|------|------|-------------|
| **交易** | tcp://180.168.146.187:10131 | tcp://218.202.237.33:10030 |
| **行情** | tcp://180.168.146.187:10211 | tcp://218.202.237.33:10031 |

### 测试账号

访问 https://www.simnow.com.cn/ 注册 SimNow 模拟账号

### 文档

- [CTPFuture.Net GitHub](https://github.com/pseudocodes/CTPFuture.Net)
- [CTP API 官方文档](http://www.sfit.com.cn/5_2_DocumentDown.htm)
- [SimNow 官网](https://www.simnow.com.cn/)

---

## 🎯 快速开始模板

创建新项目：

```bash
# 1. 创建项目
dotnet new console -n MyCTPProject
cd MyCTPProject

# 2. 安装包
dotnet add package CTPFuture.Net --version 6.3.15.5
dotnet add package CTPMarketData.Core  # 如果已发布

# 3. 复制示例代码
# 参考上面的完整示例

# 4. 运行
dotnet run
```

---

**祝您开发顺利！** 🚀

