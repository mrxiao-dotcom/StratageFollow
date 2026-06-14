# CTP账户配置指南

## 一、系统架构

系统使用两层架构管理CTP账户：

```
┌─────────────────────────────────────────────────────────────┐
│                    CtpTraderService                         │
│              (核心服务，管理所有CTP会话)                      │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    CtpTraderSession                          │
│         (每个账户一个会话，处理登录、数据查询)                  │
│                                                                 │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │
│  │ TradeClient │  │  资金缓存    │  │ 持仓缓存    │          │
│  │  (官方SDK)  │  │BalanceInfo  │  │PositionItem │          │
│  └─────────────┘  └─────────────┘  └─────────────┘          │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                  SQLite数据库 (ctpdata.db)                    │
│                   %APPDATA%\CtpDataMonitor\                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 二、账户配置

### 2.1 字段说明

| 字段 | 必填 | 说明 | 示例 |
|------|------|------|------|
| Name | 是 | 账户名称（自定义） | "实盘账户A" |
| BrokerId | 是 | 经纪商代码 | "9999" |
| UserId | 是 | 交易账号 | "000000001" |
| Password | 是 | 交易密码 | "******" |
| FrontAddress | 是 | 前置地址 | "tcp://218.202.42.147:41205" |
| AuthCode | 否 | 认证码（CTP 7x24需要） | "******" |
| AppId | 否 | 应用ID（CTP 7x24需要） | "******" |
| InitialFund | 否 | 初始资金（计算盈亏用） | 1000000.00 |

### 2.2 常用经纪商配置

#### SimNow 测试环境
```
BrokerId: 9999
交易前置: tcp://218.202.42.147:41205
行情前置: tcp://218.202.42.126:41213
```

#### 期货公司
联系期货公司获取：
- BrokerId
- 交易前置地址
- 行情前置地址
- AuthCode 和 AppId（7x24交易必需）

### 2.3 在UI中添加账户

1. 打开程序主界面
2. 点击"账户"标签页
3. 点击"配置账户"按钮
4. 点击"新增账户"
5. 填写所有必填字段
6. 点击"测试连接"验证配置
7. 点击"保存"

---

## 三、连接测试

### 3.1 测试方法

在账户配置弹窗中：
1. 填写完账户信息后
2. 点击"测试连接"按钮
3. 系统会尝试连接CTP前置并登录

### 3.2 测试代码流程

```csharp
// AccountViewModel.cs - TestConnectionAsync
public async Task TestConnectionAsync()
{
    // 1. 创建测试账户对象
    var testAccount = new Account
    {
        Name = EditName,
        BrokerId = EditBrokerId,
        UserId = EditUserId,
        Password = EditPassword,
        FrontAddress = EditFrontAddress,
        AuthCode = EditAuthCode,
        AppId = EditAppId
    };

    // 2. 调用CTP服务测试连接
    var result = await _ctpTraderService.TestConnectionAsync(testAccount);

    // 3. 显示结果
    if (result.Success)
    {
        // 连接成功
    }
    else
    {
        // 显示错误信息
    }
}
```

---

## 四、登录与登出

### 4.1 单个账户操作

```csharp
// 登录
_ctpTraderService.Login(accountId);

// 登出
_ctpTraderService.Logout(accountId);

// 查询资金
var balance = _ctpTraderService.GetBalance(accountId);

// 查询持仓
var positions = _ctpTraderService.GetPositions(accountId);
```

### 4.2 批量操作

```csharp
// 批量登录
await _ctpTraderService.LoginAllAsync();

// 批量登出
_ctpTraderService.LogoutAll();
```

### 4.3 登录流程

```
连接前置 → 用户认证 → 结算信息确认 → 查询资金/持仓
    │           │              │              │
    ▼           ▼              ▼              ▼
 OnFrontConnected  OnRspAuthenticate  OnRspSettlementInfoConfirm  OnRspQryTradingAccount
                                                              ↓
                                                    OnRspQryInvestorPosition
```

---

## 五、数据查询

### 5.1 查询方法

```csharp
// 查询资金账户
_ctpTraderService.QueryTradingAccount(accountId);

// 查询持仓
_ctpTraderService.QueryInvestorPosition(accountId);

// 查询所有持仓（多账户）
_ctpTraderService.QueryAllInvestorPositions();

// 查询指定合约
_ctpTraderService.QueryInstrument(accountId, "IF2506");

// 查询所有合约（首次需要，缓存后跳过）
_ctpTraderService.QueryAllInstruments(accountId);
```

### 5.2 数据缓存

登录后系统会自动查询并缓存以下数据：

| 数据类型 | 缓存位置 | 说明 |
|----------|----------|------|
| 资金信息 | `BalanceInfo` | 保存在会话内存中 |
| 持仓明细 | `PositionItem` | 保存在会话内存中 |
| 合约信息 | `InstrumentCacheService` | 全局缓存，每周自动更新 |

### 5.3 合约缓存优化

合约信息从 `InstrumentCacheService` 管理：

- **首次登录**：从CTP查询所有合约，保存到本地文件
- **后续登录**：直接从缓存加载，跳过查询
- **自动更新**：每周一中午12点清空缓存，下次登录自动重新查询

```csharp
// 缓存文件位置
Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "instrument_cache.json")
```

---

## 六、数据存储

### 6.1 数据库

SQLite数据库：`%APPDATA%\CtpDataMonitor\data\ctpdata.db`

主要表：
- `Accounts` - 账户配置
- `PushConfigs` - 推送配置
- `PushHistories` - 推送历史

### 6.2 缓存文件

| 文件 | 路径 | 说明 |
|------|------|------|
| instrument_cache.json | %APPDATA%\CtpDataMonitor\data\ | 合约信息缓存 |
| EquityHistory/*.json | %APPDATA%\CtpDataMonitor\EquityHistory\ | 净值历史 |

---

## 七、事件订阅

### 7.1 订阅连接状态变化

```csharp
_ctpTraderService.OnConnectionChanged += (sender, e) =>
{
    Console.WriteLine($"账户 {e.AccountId} 连接状态: {e.IsConnected}");
};
```

### 7.2 订阅资金更新

```csharp
_ctpTraderService.OnBalanceUpdated += (sender, e) =>
{
    var balance = e.Balance;
    Console.WriteLine($"资金更新: {balance.Balance:N2}");
};
```

### 7.3 订阅持仓更新

```csharp
_ctpTraderService.OnPositionUpdated += (sender, e) =>
{
    var position = e.Position;
    Console.WriteLine($"持仓更新: {position.InstrumentId} {position.Position}手");
};
```

---

## 八、完整使用示例

```csharp
public class MyService
{
    private readonly CtpTraderService _ctpService;

    public MyService(CtpTraderService ctpService)
    {
        _ctpService = ctpService;

        // 订阅事件
        _ctpService.OnBalanceUpdated += OnBalanceUpdated;
        _ctpService.OnPositionUpdated += OnPositionUpdated;
    }

    // 1. 初始化时注册账户（从数据库加载）
    public async Task InitializeAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var accountRepo = scope.ServiceProvider.GetRequiredService<AccountRepository>();
        var accounts = await accountRepo.GetAllAsync();

        foreach (var account in accounts)
        {
            _ctpService.RegisterAccount(account);
        }
    }

    // 2. 登录所有账户
    public async Task LoginAllAccountsAsync()
    {
        await _ctpService.LoginAllAsync();
    }

    // 3. 获取所有账户余额
    public void GetAllBalances()
    {
        var balances = _ctpService.GetAllBalances();
        foreach (var balance in balances)
        {
            Console.WriteLine($"{balance.AccountName}: {balance.Balance:N2}");
        }
    }

    // 4. 事件处理
    private void OnBalanceUpdated(object? sender, TraderBalanceEventArgs e)
    {
        Console.WriteLine($"账户{e.Balance.AccountId}资金更新");
    }

    private void OnPositionUpdated(object? sender, TraderPositionEventArgs e)
    {
        Console.WriteLine($"持仓更新: {e.Position.InstrumentId}");
    }
}
```

---

## 九、常见问题

### Q1: 测试连接失败
- 检查网络是否通畅
- 确认前置地址是否正确
- 确认BrokerId是否正确
- 如果是7x24环境，确认已填写AuthCode和AppId

### Q2: 登录成功但没有数据
- 确认账户有交易权限
- 检查是否需要先确认结算信息
- 查看日志中的具体错误信息

### Q3: 合约乘数为0
- 这是因为合约信息没有查询成功
- 系统会从全局缓存补充
- 如果缓存也没有，会使用默认值1

### Q4: 如何查看账户登录状态
- UI界面上账户名称旁边的指示灯
- 绿色表示已连接，灰色表示未连接
