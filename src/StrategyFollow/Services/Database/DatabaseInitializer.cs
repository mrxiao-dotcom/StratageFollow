using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace StrategyFollow.Services.Database;

public class DatabaseInitializer
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(string connectionString, ILogger<DatabaseInitializer> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("开始初始化数据库...");

        await CreateTablesAsync();
        await InsertDefaultSettingsAsync();

        _logger.LogInformation("数据库初始化完成");
    }

    private async Task CreateTablesAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        // 1. 安全迁移：先检查并添加缺失的列，确保迁移在表创建之前完成
        await MigrateTableColumnsAsync(connection, "Strategies", new[]
        {
            ("IsSelected", "INTEGER NOT NULL DEFAULT 1"),
        });

        await MigrateTableColumnsAsync(connection, "StrategyItems", new[]
        {
            ("Status",        "TEXT NOT NULL DEFAULT '监控中'"),
            ("EffectiveDate", "TEXT NOT NULL"),
            ("ExpiredDate",   "TEXT"),
            ("IsTriggered",  "INTEGER NOT NULL DEFAULT 0"),
            ("TriggerTime",  "TEXT"),
            ("CurrentPrice", "REAL"),
        });

        // 单独迁移 StrategyCreatedAt（先添加可空列，再回填默认值）
        await MigrateStrategyCreatedAtColumnAsync(connection);

        await MigrateTableColumnsAsync(connection, "Instruments", new[]
        {
            ("Name",         "TEXT"),
            ("ProductClass", "TEXT"),
            ("ExchangeId",   "TEXT"),
        });

        // 2. 创建表结构（使用 IF NOT EXISTS避免覆盖已存在的表）
        var sql = @"
            -- 策略表
            CREATE TABLE IF NOT EXISTS Strategies (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ExternalId INTEGER NOT NULL,
                Title TEXT NOT NULL,
                TradeDate TEXT NOT NULL,
                Summary TEXT NOT NULL,
                Content TEXT,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT,
                ImportedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                IsSelected INTEGER NOT NULL DEFAULT 1
            );
            CREATE INDEX IF NOT EXISTS idx_strategies_tradedate ON Strategies(TradeDate);
            CREATE INDEX IF NOT EXISTS idx_strategies_externalid ON Strategies(ExternalId);
            CREATE INDEX IF NOT EXISTS idx_strategies_isselected ON Strategies(IsSelected);

            -- 策略品种项表（包含状态字段）
            CREATE TABLE IF NOT EXISTS StrategyItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                StrategyId INTEGER NOT NULL,
                Contract TEXT NOT NULL,
                ContractCode TEXT NOT NULL,
                Direction TEXT NOT NULL,
                EntryRangeMin REAL NOT NULL,
                EntryRangeMax REAL NOT NULL,
                StopLoss REAL,
                TakeProfit REAL,
                Logic TEXT,
                Status TEXT NOT NULL DEFAULT '监控中',
                StrategyCreatedAt TEXT NOT NULL,
                EffectiveDate TEXT NOT NULL,
                ExpiredDate TEXT,
                FOREIGN KEY (StrategyId) REFERENCES Strategies(Id) ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS idx_strategyitems_contract ON StrategyItems(ContractCode);
            CREATE INDEX IF NOT EXISTS idx_strategyitems_strategy ON StrategyItems(StrategyId);
            CREATE INDEX IF NOT EXISTS idx_strategyitems_status ON StrategyItems(Status);

            -- 持仓记录表
            CREATE TABLE IF NOT EXISTS Positions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                StrategyItemId INTEGER NOT NULL,
                StrategyId INTEGER NOT NULL,
                OrderId TEXT NOT NULL UNIQUE,
                InstrumentId TEXT NOT NULL,
                Direction TEXT NOT NULL,
                OpenPrice REAL NOT NULL,
                OpenQuantity INTEGER NOT NULL,
                OpenDate TEXT NOT NULL,
                OpenTime TEXT NOT NULL,
                Status TEXT NOT NULL DEFAULT '持仓中',
                ClosePrice REAL,
                CloseDate TEXT,
                CloseTime TEXT,
                CloseReason TEXT,
                FloatingProfit REAL DEFAULT 0,
                Commission REAL DEFAULT 0,
                CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                UpdatedAt TEXT,
                FOREIGN KEY (StrategyItemId) REFERENCES StrategyItems(Id),
                FOREIGN KEY (StrategyId) REFERENCES Strategies(Id)
            );
            CREATE INDEX IF NOT EXISTS idx_positions_status ON Positions(Status);
            CREATE INDEX IF NOT EXISTS idx_positions_instrument ON Positions(InstrumentId);
            CREATE INDEX IF NOT EXISTS idx_positions_opendate ON Positions(OpenDate);

            -- 交易统计表
            CREATE TABLE IF NOT EXISTS TradeStats (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                StatDate TEXT NOT NULL UNIQUE,
                TotalStrategies INTEGER DEFAULT 0,
                TotalSignals INTEGER DEFAULT 0,
                TotalPositions INTEGER DEFAULT 0,
                TotalProfit INTEGER DEFAULT 0,
                TotalLoss INTEGER DEFAULT 0,
                TotalProfitAmount REAL DEFAULT 0,
                TotalLossAmount REAL DEFAULT 0,
                MaxProfit REAL DEFAULT 0,
                MaxLoss REAL DEFAULT 0,
                NetProfit REAL DEFAULT 0,
                UpdatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            CREATE INDEX IF NOT EXISTS idx_tradestats_date ON TradeStats(StatDate);

            -- 应用设置表
            CREATE TABLE IF NOT EXISTS AppSettings (
                Key TEXT PRIMARY KEY,
                Value TEXT NOT NULL,
                Description TEXT,
                UpdatedAt TEXT DEFAULT CURRENT_TIMESTAMP
            );

            -- 合约信息表
            CREATE TABLE IF NOT EXISTS Instruments (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                InstrumentId TEXT NOT NULL UNIQUE,
                Name TEXT,
                ProductClass TEXT,
                ExchangeId TEXT,
                LastPrice REAL,
                BidPrice1 REAL,
                BidVolume1 INTEGER,
                AskPrice1 REAL,
                AskVolume1 INTEGER,
                LastUpdateTime TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            CREATE INDEX IF NOT EXISTS idx_instruments_id ON Instruments(InstrumentId);

            -- CTP 连接配置组表
            CREATE TABLE IF NOT EXISTS CtpProfiles (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                IsDefault INTEGER NOT NULL DEFAULT 0,
                BrokerId TEXT NOT NULL DEFAULT '9999',
                UserId TEXT NOT NULL,
                Password TEXT NOT NULL,
                AppId TEXT NOT NULL DEFAULT 'simnow_client_test',
                AuthCode TEXT,
                UserProductInfo TEXT,
                TradeAddress TEXT NOT NULL,
                MdAddress TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT,
                Remark TEXT
            );
        ";

        await using var createCmd = connection.CreateCommand();
        createCmd.CommandText = sql;
        await createCmd.ExecuteNonQueryAsync();

        _logger.LogInformation("数据库表结构创建/验证完成");
    }

    /// <summary>
    /// 安全地为表添加列（仅当列不存在时）
    /// </summary>
    private async Task MigrateTableColumnsAsync(SqliteConnection connection, string tableName,
        IEnumerable<(string columnName, string columnDef)> columns)
    {
        foreach (var (colName, colDef) in columns)
        {
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = $"PRAGMA table_info({tableName})";
            var reader = await cmd.ExecuteReaderAsync();
            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (await reader.ReadAsync())
            {
                existingColumns.Add(reader.GetString(1));
            }

            if (!existingColumns.Contains(colName))
            {
                await using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {colName} {colDef}";
                await alterCmd.ExecuteNonQueryAsync();
                _logger.LogInformation("数据库迁移: 表 {Table} 添加列 {Column}", tableName, colName);
            }
        }
    }

    /// <summary>
    /// 迁移 StrategyCreatedAt 列（添加可空列并回填默认值）
    /// </summary>
    private async Task MigrateStrategyCreatedAtColumnAsync(SqliteConnection connection)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "PRAGMA table_info(StrategyItems)";
        var reader = await cmd.ExecuteReaderAsync();
        var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (await reader.ReadAsync())
        {
            existingColumns.Add(reader.GetString(1));
        }

        if (!existingColumns.Contains("StrategyCreatedAt"))
        {
            // 1. 添加可空列
            await using (var alterCmd = connection.CreateCommand())
            {
                alterCmd.CommandText = "ALTER TABLE StrategyItems ADD COLUMN StrategyCreatedAt TEXT";
                await alterCmd.ExecuteNonQueryAsync();
            }
            _logger.LogInformation("数据库迁移: 表 StrategyItems 添加列 StrategyCreatedAt");

            // 2. 回填默认值（使用 EffectiveDate 或当前日期）
            await using (var updateCmd = connection.CreateCommand())
            {
                updateCmd.CommandText = @"
                    UPDATE StrategyItems 
                    SET StrategyCreatedAt = EffectiveDate || ' 00:00:00'
                    WHERE StrategyCreatedAt IS NULL";
                var affected = await updateCmd.ExecuteNonQueryAsync();
                _logger.LogInformation("数据库迁移: 已回填 {Count} 条 StrategyCreatedAt 数据", affected);
            }
        }
    }

    private async Task InsertDefaultSettingsAsync()
    {
        var defaultSettings = new[]
        {
            ("Ctp_BrokerId", "", "期货公司BrokerID"),
            ("Ctp_UserId", "", "交易账号"),
            ("Ctp_Password", "", "交易密码"),
            ("Ctp_AppId", "simnow_client_test", "AppID"),
            ("Ctp_AuthCode", "", "认证码"),
            ("Ctp_TradeAddress", "tcp://218.202.237.33:10202", "交易服务器地址"),
            ("Ctp_MdAddress", "tcp://218.202.237.33:10203", "行情服务器地址"),
            ("Api_Token", "", "策略API的Token"),
            ("Api_BaseUrl", "http://localhost:8082", "策略API地址"),
            ("Trading_DefaultLot", "1", "默认开仓手数"),
            ("Trading_AutoStart", "false", "是否自动启动监控"),
            ("History_RetentionDays", "5", "历史策略保留天数")
        };

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        foreach (var (key, value, description) in defaultSettings)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT OR IGNORE INTO AppSettings (Key, Value, Description, UpdatedAt)
                VALUES (@key, @value, @description, @updatedAt)";
            command.Parameters.AddWithValue("@key", key);
            command.Parameters.AddWithValue("@value", value);
            command.Parameters.AddWithValue("@description", description);
            command.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("o"));
            await command.ExecuteNonQueryAsync();
        }

        _logger.LogInformation("默认配置项插入完成");
    }
}
