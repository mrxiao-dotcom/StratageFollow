using Microsoft.Data.Sqlite;
using StrategyFollow.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace StrategyFollow.Services.Database;

public class DatabaseService : IDisposable
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseService> _logger;
    private readonly ConcurrentDictionary<string, object> _lockObjects = new();

    public DatabaseService(string connectionString, ILogger<DatabaseService> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    private object GetLockObject(string key) => _lockObjects.GetOrAdd(key, _ => new object());

    public async Task<List<Strategy>> GetStrategiesAsync(DateTime? tradeDate = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var strategies = new List<Strategy>();
        await using var command = connection.CreateCommand();

        if (tradeDate.HasValue)
        {
            command.CommandText = @"
                SELECT Id, ExternalId, Title, TradeDate, Summary, Content, CreatedAt, UpdatedAt, ImportedAt, IsSelected
                FROM Strategies WHERE date(TradeDate) = date(@tradeDate)
                ORDER BY CreatedAt DESC";
            command.Parameters.AddWithValue("@tradeDate", tradeDate.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            command.CommandText = @"
                SELECT Id, ExternalId, Title, TradeDate, Summary, Content, CreatedAt, UpdatedAt, ImportedAt, IsSelected
                FROM Strategies ORDER BY TradeDate DESC, CreatedAt DESC";
        }

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            strategies.Add(new Strategy
            {
                Id = reader.GetInt32(0),
                ExternalId = reader.GetInt32(1),
                Title = reader.GetString(2),
                TradeDate = DateTime.Parse(reader.GetString(3)),
                Summary = reader.GetString(4),
                Content = reader.IsDBNull(5) ? null : reader.GetString(5),
                CreatedAt = DateTime.Parse(reader.GetString(6)),
                UpdatedAt = reader.IsDBNull(7) ? null : DateTime.Parse(reader.GetString(7)),
                ImportedAt = DateTime.Parse(reader.GetString(8)),
                IsSelected = reader.GetBoolean(9)
            });
        }

        return strategies;
    }

    public async Task<Strategy?> GetStrategyByIdAsync(int id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, ExternalId, Title, TradeDate, Summary, Content, CreatedAt, UpdatedAt, ImportedAt, IsSelected
            FROM Strategies WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var strategy = new Strategy
            {
                Id = reader.GetInt32(0),
                ExternalId = reader.GetInt32(1),
                Title = reader.GetString(2),
                TradeDate = DateTime.Parse(reader.GetString(3)),
                Summary = reader.GetString(4),
                Content = reader.IsDBNull(5) ? null : reader.GetString(5),
                CreatedAt = DateTime.Parse(reader.GetString(6)),
                UpdatedAt = reader.IsDBNull(7) ? null : DateTime.Parse(reader.GetString(7)),
                ImportedAt = DateTime.Parse(reader.GetString(8)),
                IsSelected = reader.GetBoolean(9)
            };

            strategy.Items = await GetStrategyItemsAsync(strategy.Id);
            return strategy;
        }

        return null;
    }

    public async Task<int> SaveStrategyAsync(Strategy strategy)
    {
        lock (GetLockObject("strategy"))
        {
            return SaveStrategySync(strategy).GetAwaiter().GetResult();
        }
    }

    private async Task<int> SaveStrategySync(Strategy strategy)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT OR REPLACE INTO Strategies (ExternalId, Title, TradeDate, Summary, Content, CreatedAt, UpdatedAt, ImportedAt, IsSelected)
            VALUES (@externalId, @title, @tradeDate, @summary, @content, @createdAt, @updatedAt, @importedAt, @isSelected);
            SELECT last_insert_rowid();";

        command.Parameters.AddWithValue("@externalId", strategy.ExternalId);
        command.Parameters.AddWithValue("@title", strategy.Title);
        command.Parameters.AddWithValue("@tradeDate", strategy.TradeDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@summary", strategy.Summary);
        command.Parameters.AddWithValue("@content", strategy.Content ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@createdAt", strategy.CreatedAt.ToString("o"));
        command.Parameters.AddWithValue("@updatedAt", strategy.UpdatedAt?.ToString("o") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@importedAt", strategy.ImportedAt.ToString("o"));
        command.Parameters.AddWithValue("@isSelected", strategy.IsSelected ? 1 : 0);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<List<StrategyItem>> GetStrategyItemsAsync(int strategyId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var items = new List<StrategyItem>();
        await using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, StrategyId, Contract, ContractCode, Direction, EntryRangeMin, EntryRangeMax, StopLoss, TakeProfit, Logic,
                   Status, EffectiveDate, ExpiredDate, IsTriggered, TriggerTime, CurrentPrice, StrategyCreatedAt
            FROM StrategyItems WHERE StrategyId = @strategyId";
        command.Parameters.AddWithValue("@strategyId", strategyId);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadStrategyItem(reader));
        }

        return items;
    }

    private StrategyItem ReadStrategyItem(SqliteDataReader reader)
    {
        return new StrategyItem
        {
            Id = reader.GetInt32(0),
            StrategyId = reader.GetInt32(1),
            Contract = reader.GetString(2),
            ContractCode = reader.GetString(3),
            Direction = reader.GetString(4),
            EntryRangeMin = reader.GetDecimal(5),
            EntryRangeMax = reader.GetDecimal(6),
            StopLoss = reader.IsDBNull(7) ? null : reader.GetDecimal(7),
            TakeProfit = reader.IsDBNull(8) ? null : reader.GetDecimal(8),
            Logic = reader.IsDBNull(9) ? null : reader.GetString(9),
            Status = reader.IsDBNull(10) ? "监控中" : reader.GetString(10),
            EffectiveDate = reader.IsDBNull(11) ? DateTime.Today : DateTime.Parse(reader.GetString(11)),
            ExpiredDate = reader.IsDBNull(12) ? null : DateTime.Parse(reader.GetString(12)),
            IsTriggered = reader.IsDBNull(13) ? false : reader.GetInt32(13) == 1,
            TriggerTime = reader.IsDBNull(14) ? null : DateTime.Parse(reader.GetString(14)),
            CurrentPrice = reader.IsDBNull(15) ? null : reader.GetDecimal(15),
            StrategyCreatedAt = reader.IsDBNull(16) ? DateTime.Now : DateTime.Parse(reader.GetString(16))
        };
    }

    public async Task SaveStrategyItemsAsync(int strategyId, List<StrategyItem> items, DateTime tradeDate)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        foreach (var item in items)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO StrategyItems (StrategyId, Contract, ContractCode, Direction, EntryRangeMin, EntryRangeMax,
                                          StopLoss, TakeProfit, Logic, Status, StrategyCreatedAt, EffectiveDate)
                VALUES (@strategyId, @contract, @contractCode, @direction, @entryRangeMin, @entryRangeMax,
                        @stopLoss, @takeProfit, @logic, '监控中', @strategyCreatedAt, @effectiveDate)";

            command.Parameters.AddWithValue("@strategyId", strategyId);
            command.Parameters.AddWithValue("@contract", item.Contract);
            command.Parameters.AddWithValue("@contractCode", item.ContractCode);
            command.Parameters.AddWithValue("@direction", item.Direction);
            command.Parameters.AddWithValue("@entryRangeMin", item.EntryRangeMin);
            command.Parameters.AddWithValue("@entryRangeMax", item.EntryRangeMax);
            command.Parameters.AddWithValue("@stopLoss", item.StopLoss ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@takeProfit", item.TakeProfit ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@logic", item.Logic ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@strategyCreatedAt", item.StrategyCreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@effectiveDate", tradeDate.ToString("yyyy-MM-dd"));

            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<StrategyItem>> GetMonitoredItemsAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var items = new List<StrategyItem>();
        await using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT si.Id, si.StrategyId, si.Contract, si.ContractCode, si.Direction,
                   si.EntryRangeMin, si.EntryRangeMax, si.StopLoss, si.TakeProfit, si.Logic,
                   si.Status, si.EffectiveDate, si.ExpiredDate, si.IsTriggered, si.TriggerTime, si.CurrentPrice, si.StrategyCreatedAt
            FROM StrategyItems si
            WHERE si.Status = '监控中'
              AND (si.ExpiredDate IS NULL OR si.ExpiredDate > date('now'))
            ORDER BY si.EffectiveDate DESC, si.Id DESC";

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadStrategyItem(reader));
        }

        return items;
    }

    /// <summary>
    /// 将昨日且未开仓的品种标记为已过期。
    /// 20:00 自动刷新时调用，或手动刷新时判断日期跨越后调用。
    /// </summary>
    /// <param name="today">今日日期</param>
    /// <returns>被标记为过期的品种数量</returns>
    /// <summary>
    /// 将昨日导入但未开仓的品种标记为过期（只处理最近7天内导入的品种）
    /// </summary>
    public async Task<int> ExpireYesterdayItemsAsync(DateTime today)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        // 只对最近7天内导入且尚未触发/开仓的品种标记为过期
        var cutoffDate = today.AddDays(-7).ToString("yyyy-MM-dd");
        command.CommandText = $@"
            UPDATE StrategyItems
            SET Status = '已过期', ExpiredDate = @today
            WHERE Status = '监控中'
              AND EffectiveDate >= @cutoffDate
              AND EffectiveDate < @today
              AND IsTriggered = 0
              AND Id NOT IN (
                  SELECT StrategyItemId FROM Positions
                  WHERE Status IN ('持仓中', '已平仓')
              )";
        command.Parameters.AddWithValue("@today", today.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@cutoffDate", cutoffDate);

        var affected = await command.ExecuteNonQueryAsync();
        _logger.LogInformation("已标记 {Count} 个品种为已过期（EffectiveDate 在 {Cutoff} 和 {Today} 之间）", 
            affected, cutoffDate, today.ToString("yyyy-MM-dd"));
        return affected;
    }

    /// <summary>
    /// 根据策略的TradeDate更新品种的EffectiveDate，并恢复状态为"监控中"（修复历史数据）
    /// </summary>
    public async Task<int> FixEffectiveDateAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE StrategyItems
            SET EffectiveDate = (
                SELECT date(s.TradeDate) FROM Strategies s 
                WHERE s.Id = StrategyItems.StrategyId
            ),
            Status = '监控中',
            ExpiredDate = NULL
            WHERE Status = '已过期'
              AND EXISTS (
                  SELECT 1 FROM Strategies s 
                  WHERE s.Id = StrategyItems.StrategyId 
              )";

        var affected = await command.ExecuteNonQueryAsync();
        _logger.LogInformation("已修复 {Count} 条品种的EffectiveDate并恢复为监控中", affected);
        return affected;
    }

    public async Task UpdateItemStatusAsync(int itemId, string status)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE StrategyItems SET Status = @status WHERE Id = @id";
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@id", itemId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateItemTriggerStatusAsync(int itemId, bool isTriggered, decimal? currentPrice)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE StrategyItems 
            SET IsTriggered = @isTriggered, 
                TriggerTime = @triggerTime, 
                CurrentPrice = @currentPrice,
                Status = CASE WHEN @isTriggered = 1 THEN '已触发' ELSE Status END
            WHERE Id = @id";
        command.Parameters.AddWithValue("@isTriggered", isTriggered ? 1 : 0);
        command.Parameters.AddWithValue("@triggerTime", isTriggered ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value);
        command.Parameters.AddWithValue("@currentPrice", currentPrice ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@id", itemId);
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// 更新策略品种的开仓状态
    /// </summary>
    public async Task UpdateItemOpenedStatusAsync(int itemId, bool isOpened)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE StrategyItems 
            SET Status = CASE 
                WHEN @isOpened = 1 THEN '已开仓' 
                ELSE Status 
            END
            WHERE Id = @id";
        command.Parameters.AddWithValue("@isOpened", isOpened ? 1 : 0);
        command.Parameters.AddWithValue("@id", itemId);
        await command.ExecuteNonQueryAsync();
        
        _logger.LogInformation("更新策略品种状态: Id={ItemId}, IsOpened={IsOpened}", itemId, isOpened);
    }

    /// <summary>
    /// 获取最新策略品种（最近几天内的策略，用于"最新策略"区域）
    /// </summary>
    public async Task<List<StrategyItem>> GetLatestItemsAsync(int days = 2)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var items = new List<StrategyItem>();
        await using var command = connection.CreateCommand();
        
        // 获取最近N天内的策略
        command.CommandText = @"
            SELECT si.Id, si.StrategyId, si.Contract, si.ContractCode, si.Direction, si.EntryRangeMin, si.EntryRangeMax, 
                   si.StopLoss, si.TakeProfit, si.Logic, si.Status, si.EffectiveDate, si.ExpiredDate, 
                   si.IsTriggered, si.TriggerTime, si.CurrentPrice, si.StrategyCreatedAt
            FROM StrategyItems si
            WHERE si.Status = '监控中'
              AND si.EffectiveDate >= @cutoffDate
              AND (si.ExpiredDate IS NULL OR si.ExpiredDate > @today)
              AND si.Id NOT IN (
                  SELECT StrategyItemId FROM Positions 
                  WHERE Status IN ('持仓中', '已平仓')
              )
            ORDER BY si.EffectiveDate DESC, si.Id DESC";
        
        var cutoffDate = DateTime.Now.AddDays(-days).ToString("yyyy-MM-dd");
        command.Parameters.AddWithValue("@cutoffDate", cutoffDate);
        command.Parameters.AddWithValue("@today", DateTime.Now.ToString("yyyy-MM-dd"));
        
        _logger.LogInformation("查询有效品种: Status='监控中', EffectiveDate >= {CutoffDate}, 天数={Days}", 
            cutoffDate, days);
        
        // 诊断：检查数据库中有哪些 Status 值
        await using (var diagCmd = connection.CreateCommand())
        {
            diagCmd.CommandText = "SELECT DISTINCT Status FROM StrategyItems";
            var statuses = new List<string>();
            await using (var diagReader = await diagCmd.ExecuteReaderAsync())
            {
                while (await diagReader.ReadAsync())
                    statuses.Add(diagReader.GetString(0));
            }
            _logger.LogInformation("数据库中的Status值: [{Statuses}]", string.Join(", ", statuses));
        }
        
        // 诊断：检查最近几条记录的 EffectiveDate
        await using (var dateCmd = connection.CreateCommand())
        {
            dateCmd.CommandText = "SELECT EffectiveDate, Status, ContractCode FROM StrategyItems ORDER BY Id DESC LIMIT 5";
            await using (var dateReader = await dateCmd.ExecuteReaderAsync())
            {
                while (await dateReader.ReadAsync())
                {
                    var effDate = dateReader.IsDBNull(0) ? "NULL" : dateReader.GetString(0);
                    var status = dateReader.IsDBNull(1) ? "NULL" : dateReader.GetString(1);
                    var code = dateReader.IsDBNull(2) ? "NULL" : dateReader.GetString(2);
                    _logger.LogInformation("样本记录: EffectiveDate={EffDate}, Status={Status}, ContractCode={Code}", 
                        effDate, status, code);
                }
            }
        }

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadStrategyItem(reader));
        }
        
        _logger.LogInformation("查询返回 {Count} 条品种", items.Count);

        return items;
    }

    /// <summary>
    /// 获取历史策略品种（用于"历史策略"区域，从最新策略日期往前数N天内的，监控中未触发的，去重）
    /// </summary>
    public async Task<List<StrategyItem>> GetHistoryItemsForDedupAsync(int days)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        
        var items = new List<StrategyItem>();
        
        // 获取数据库中最新的策略日期
        await using (var maxDateCmd = connection.CreateCommand())
        {
            maxDateCmd.CommandText = "SELECT MAX(EffectiveDate) FROM StrategyItems";
            var maxDateResult = await maxDateCmd.ExecuteScalarAsync();
            var maxDate = maxDateResult != DBNull.Value ? Convert.ToString(maxDateResult) : null;
            _logger.LogInformation("数据库最新策略日期: {MaxDate}", maxDate ?? "无");
        }
        
        // 诊断：查看最近的数据分布
        await using (var diagCmd = connection.CreateCommand())
        {
            diagCmd.CommandText = "SELECT EffectiveDate, COUNT(*) FROM StrategyItems WHERE Status='监控中' GROUP BY EffectiveDate ORDER BY EffectiveDate DESC LIMIT 10";
            await using var diagReader = await diagCmd.ExecuteReaderAsync();
            var sb = new System.Text.StringBuilder("策略日期分布: ");
            while (await diagReader.ReadAsync())
            {
                sb.Append($"{diagReader.GetString(0)}({diagReader.GetInt32(1)}) ");
            }
            _logger.LogInformation(sb.ToString());
        }
        
        // 获取最新策略日期，然后从该日期往前数N天
        var latestDateCmd = connection.CreateCommand();
        latestDateCmd.CommandText = "SELECT MAX(EffectiveDate) FROM StrategyItems WHERE Status='监控中'";
        var latestDateObj = await latestDateCmd.ExecuteScalarAsync();
        
        if (latestDateObj == null || latestDateObj == DBNull.Value)
        {
            _logger.LogInformation("没有找到监控中的策略");
            return items;
        }
        
        var latestDate = Convert.ToDateTime(latestDateObj).Date;
        var cutoffDate = latestDate.AddDays(-days);
        var latestDateStr = latestDate.ToString("yyyy-MM-dd");
        var cutoffDateStr = cutoffDate.ToString("yyyy-MM-dd");
        
        await using var command = connection.CreateCommand();
        command.CommandText = $@"
            WITH RankedItems AS (
                SELECT 
                    si.*,
                    ROW_NUMBER() OVER (PARTITION BY si.ContractCode, si.Direction ORDER BY si.EffectiveDate DESC, si.Id DESC) as rn
                FROM StrategyItems si
                WHERE si.Status = '监控中'
                  AND si.IsTriggered = 0
                  AND (si.ExpiredDate IS NULL OR si.ExpiredDate > @today)
                  AND si.EffectiveDate >= @cutoffDate
                  AND si.EffectiveDate < @latestDate
                  AND si.Id NOT IN (
                      SELECT StrategyItemId FROM Positions 
                      WHERE Status IN ('持仓中', '已平仓')
                  )
            )
            SELECT Id, StrategyId, Contract, ContractCode, Direction, EntryRangeMin, EntryRangeMax, StopLoss, TakeProfit, Logic,
                   Status, EffectiveDate, ExpiredDate, IsTriggered, TriggerTime, CurrentPrice, StrategyCreatedAt
            FROM RankedItems
            WHERE rn = 1
            ORDER BY EffectiveDate DESC, Id DESC";
        
        command.Parameters.AddWithValue("@cutoffDate", cutoffDateStr);
        command.Parameters.AddWithValue("@latestDate", latestDateStr);
        command.Parameters.AddWithValue("@today", DateTime.Today.ToString("yyyy-MM-dd"));
        
        _logger.LogInformation("查询历史品种: 最新日期={LatestDate}, EffectiveDate >= {CutoffDate} AND < {LatestDate}, 天数={Days}", 
            latestDateStr, cutoffDateStr, latestDateStr, days);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadStrategyItem(reader));
        }
        
        _logger.LogInformation("历史品种查询返回 {Count} 条", items.Count);

        return items;
    }

    /// <summary>
    /// 获取所有未触发、未开仓的监控中品种
    /// </summary>
    public async Task<List<StrategyItem>> GetActiveMonitoredItemsAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var items = new List<StrategyItem>();
        await using var command = connection.CreateCommand();
        
        command.CommandText = @"
            SELECT si.Id, si.StrategyId, si.Contract, si.ContractCode, si.Direction, si.EntryRangeMin, si.EntryRangeMax, 
                   si.StopLoss, si.TakeProfit, si.Logic, si.Status, si.EffectiveDate, si.ExpiredDate, 
                   si.IsTriggered, si.TriggerTime, si.CurrentPrice, si.StrategyCreatedAt
            FROM StrategyItems si
            WHERE si.Status = '监控中'
              AND si.IsTriggered = 0
              AND (si.ExpiredDate IS NULL OR si.ExpiredDate > @today)
              AND si.Id NOT IN (
                  SELECT StrategyItemId FROM Positions 
                  WHERE Status IN ('持仓中', '已平仓')
              )
            ORDER BY si.EffectiveDate DESC, si.Id DESC";
        
        command.Parameters.AddWithValue("@today", DateTime.Now.ToString("yyyy-MM-dd"));

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadStrategyItem(reader));
        }

        return items;
    }

    /// <summary>
    /// 获取所有监控中的品种（用于去重检查）
    /// </summary>
    public async Task<List<StrategyItem>> GetAllMonitoredItemsAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var items = new List<StrategyItem>();
        await using var command = connection.CreateCommand();
        
        command.CommandText = @"
            SELECT si.Id, si.StrategyId, si.Contract, si.ContractCode, si.Direction, si.EntryRangeMin, si.EntryRangeMax, 
                   si.StopLoss, si.TakeProfit, si.Logic, si.Status, si.EffectiveDate, si.ExpiredDate, 
                   si.IsTriggered, si.TriggerTime, si.CurrentPrice, si.StrategyCreatedAt
            FROM StrategyItems si
            WHERE si.Status = '监控中'
            ORDER BY si.EffectiveDate DESC, si.Id DESC";
        
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadStrategyItem(reader));
        }

        return items;
    }

    public async Task<List<Position>> GetPositionsAsync(string? status = null, DateTime? openDate = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var positions = new List<Position>();
        await using var command = connection.CreateCommand();

        var sql = @"
            SELECT Id, StrategyItemId, StrategyId, OrderId, InstrumentId, Direction, OpenPrice, OpenQuantity,
                   OpenDate, OpenTime, Status, ClosePrice, CloseDate, CloseTime, CloseReason, FloatingProfit,
                   Commission, CreatedAt, UpdatedAt
            FROM Positions WHERE 1=1";

        if (!string.IsNullOrEmpty(status))
        {
            sql += " AND Status = @status";
            command.Parameters.AddWithValue("@status", status);
        }

        if (openDate.HasValue)
        {
            sql += " AND date(OpenDate) = date(@openDate)";
            command.Parameters.AddWithValue("@openDate", openDate.Value.ToString("yyyy-MM-dd"));
        }

        sql += " ORDER BY OpenDate DESC, OpenTime DESC";
        command.CommandText = sql;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            positions.Add(ReadPosition(reader));
        }

        return positions;
    }

    public async Task<List<Position>> GetClosedPositionsAsync(DateTime? beforeDate = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var positions = new List<Position>();
        await using var command = connection.CreateCommand();

        var sql = @"
            SELECT Id, StrategyItemId, StrategyId, OrderId, InstrumentId, Direction, OpenPrice, OpenQuantity,
                   OpenDate, OpenTime, Status, ClosePrice, CloseDate, CloseTime, CloseReason, FloatingProfit,
                   Commission, CreatedAt, UpdatedAt
            FROM Positions 
            WHERE Status NOT IN ('监控中', '持仓中')";

        if (beforeDate.HasValue)
        {
            sql += " AND date(CloseDate) <= date(@beforeDate)";
            command.Parameters.AddWithValue("@beforeDate", beforeDate.Value.ToString("yyyy-MM-dd"));
        }

        sql += " ORDER BY CloseDate DESC, CloseTime DESC";
        command.CommandText = sql;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            positions.Add(ReadPosition(reader));
        }

        return positions;
    }

    private Position ReadPosition(SqliteDataReader reader)
    {
        return new Position
        {
            Id = reader.GetInt32(0),
            StrategyItemId = reader.GetInt32(1),
            StrategyId = reader.GetInt32(2),
            OrderId = reader.GetString(3),
            InstrumentId = reader.GetString(4),
            Direction = reader.GetString(5),
            OpenPrice = reader.GetDecimal(6),
            OpenQuantity = reader.GetInt32(7),
            OpenDate = DateTime.Parse(reader.GetString(8)),
            OpenTime = TimeSpan.Parse(reader.GetString(9)),
            Status = reader.GetString(10),
            ClosePrice = reader.IsDBNull(11) ? null : reader.GetDecimal(11),
            CloseDate = reader.IsDBNull(12) ? null : DateTime.Parse(reader.GetString(12)),
            CloseTime = reader.IsDBNull(13) ? null : TimeSpan.Parse(reader.GetString(13)),
            CloseReason = reader.IsDBNull(14) ? null : reader.GetString(14),
            FloatingProfit = reader.GetDecimal(15),
            Commission = reader.GetDecimal(16),
            CreatedAt = DateTime.Parse(reader.GetString(17)),
            UpdatedAt = reader.IsDBNull(18) ? null : DateTime.Parse(reader.GetString(18))
        };
    }

    public async Task<int> SavePositionAsync(Position position)
    {
        lock (GetLockObject("position"))
        {
            return SavePositionSync(position).GetAwaiter().GetResult();
        }
    }

    private async Task<int> SavePositionSync(Position position)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT OR REPLACE INTO Positions 
            (StrategyItemId, StrategyId, OrderId, InstrumentId, Direction, OpenPrice, OpenQuantity,
             OpenDate, OpenTime, Status, ClosePrice, CloseDate, CloseTime, CloseReason, 
             FloatingProfit, Commission, CreatedAt, UpdatedAt)
            VALUES (@strategyItemId, @strategyId, @orderId, @instrumentId, @direction, @openPrice, @openQuantity,
                    @openDate, @openTime, @status, @closePrice, @closeDate, @closeTime, @closeReason,
                    @floatingProfit, @commission, @createdAt, @updatedAt);
            SELECT last_insert_rowid();";

        command.Parameters.AddWithValue("@strategyItemId", position.StrategyItemId);
        command.Parameters.AddWithValue("@strategyId", position.StrategyId);
        command.Parameters.AddWithValue("@orderId", position.OrderId);
        command.Parameters.AddWithValue("@instrumentId", position.InstrumentId);
        command.Parameters.AddWithValue("@direction", position.Direction);
        command.Parameters.AddWithValue("@openPrice", position.OpenPrice);
        command.Parameters.AddWithValue("@openQuantity", position.OpenQuantity);
        command.Parameters.AddWithValue("@openDate", position.OpenDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@openTime", position.OpenTime.ToString());
        command.Parameters.AddWithValue("@status", position.Status);
        command.Parameters.AddWithValue("@closePrice", position.ClosePrice ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@closeDate", position.CloseDate?.ToString("yyyy-MM-dd") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@closeTime", position.CloseTime?.ToString() ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@closeReason", position.CloseReason ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@floatingProfit", position.FloatingProfit);
        command.Parameters.AddWithValue("@commission", position.Commission);
        command.Parameters.AddWithValue("@createdAt", position.CreatedAt.ToString("o"));
        command.Parameters.AddWithValue("@updatedAt", position.UpdatedAt?.ToString("o") ?? (object)DBNull.Value);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task UpdatePositionAsync(Position position)
    {
        lock (GetLockObject("position"))
        {
            UpdatePositionSync(position).GetAwaiter().GetResult();
        }
    }

    private async Task UpdatePositionSync(Position position)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Positions SET
                Status = @status,
                ClosePrice = @closePrice,
                CloseDate = @closeDate,
                CloseTime = @closeTime,
                CloseReason = @closeReason,
                FloatingProfit = @floatingProfit,
                Commission = @commission,
                UpdatedAt = @updatedAt
            WHERE Id = @id";

        command.Parameters.AddWithValue("@id", position.Id);
        command.Parameters.AddWithValue("@status", position.Status);
        command.Parameters.AddWithValue("@closePrice", position.ClosePrice ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@closeDate", position.CloseDate?.ToString("yyyy-MM-dd") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@closeTime", position.CloseTime?.ToString() ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@closeReason", position.CloseReason ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@floatingProfit", position.FloatingProfit);
        command.Parameters.AddWithValue("@commission", position.Commission);
        command.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("o"));

        await command.ExecuteNonQueryAsync();
    }

    public async Task<string?> GetSettingAsync(string key)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Value FROM AppSettings WHERE Key = @key";
        command.Parameters.AddWithValue("@key", key);

        var result = await command.ExecuteScalarAsync();
        return result?.ToString();
    }

    public async Task SetSettingAsync(string key, string value)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT OR REPLACE INTO AppSettings (Key, Value, UpdatedAt)
            VALUES (@key, @value, @updatedAt)";
        command.Parameters.AddWithValue("@key", key);
        command.Parameters.AddWithValue("@value", value);
        command.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("o"));

        await command.ExecuteNonQueryAsync();
    }

    public async Task<Dictionary<string, string>> GetAllSettingsAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var settings = new Dictionary<string, string>();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Key, Value FROM AppSettings";

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            settings[reader.GetString(0)] = reader.GetString(1);
        }

        return settings;
    }

    public async Task<(int todayStrategies, int totalStrategies, int holdingPositions, 
        decimal totalProfit, int profitCount, int lossCount, decimal maxProfit, decimal maxLoss,
        int todaySignals, int todayClosed)> GetStatisticsAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var today = DateTime.Today.ToString("yyyy-MM-dd");

        var stats = new List<(int, int, int, decimal, int, int, decimal, decimal, int, int)>();

        await using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
                SELECT 
                    (SELECT COUNT(*) FROM Strategies WHERE date(TradeDate) = date(@today)) AS TodayStrategies,
                    (SELECT COUNT(*) FROM Strategies) AS TotalStrategies,
                    (SELECT COUNT(*) FROM Positions WHERE Status = '持仓中') AS HoldingPositions,
                    (SELECT COALESCE(SUM(FloatingProfit), 0) FROM Positions WHERE Status = '持仓中') AS TotalProfit,
                    (SELECT COUNT(*) FROM Positions WHERE Status NOT IN ('监控中', '持仓中') AND FloatingProfit > 0) AS ProfitCount,
                    (SELECT COUNT(*) FROM Positions WHERE Status NOT IN ('监控中', '持仓中') AND FloatingProfit < 0) AS LossCount,
                    (SELECT COALESCE(MAX(FloatingProfit), 0) FROM Positions WHERE Status NOT IN ('监控中', '持仓中') AND FloatingProfit > 0) AS MaxProfit,
                    (SELECT COALESCE(MIN(FloatingProfit), 0) FROM Positions WHERE Status NOT IN ('监控中', '持仓中') AND FloatingProfit < 0) AS MaxLoss,
                    (SELECT COUNT(*) FROM Positions WHERE date(OpenDate) = date(@today)) AS TodaySignals,
                    (SELECT COUNT(*) FROM Positions WHERE Status NOT IN ('监控中', '持仓中') AND date(CloseDate) = date(@today)) AS TodayClosed";

            command.Parameters.AddWithValue("@today", today);

            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return (
                    reader.GetInt32(0),  // TodayStrategies
                    reader.GetInt32(1),  // TotalStrategies
                    reader.GetInt32(2),  // HoldingPositions
                    reader.GetDecimal(3), // TotalProfit
                    reader.GetInt32(4),  // ProfitCount
                    reader.GetInt32(5),  // LossCount
                    reader.GetDecimal(6), // MaxProfit
                    reader.GetDecimal(7), // MaxLoss
                    reader.GetInt32(8),  // TodaySignals
                    reader.GetInt32(9)   // TodayClosed
                );
            }
        }

        return (0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
    }

    public async Task SaveInstrumentAsync(Instrument instrument)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT OR REPLACE INTO Instruments 
            (InstrumentId, Name, ProductClass, ExchangeId, LastPrice, BidPrice1, BidVolume1, AskPrice1, AskVolume1, LastUpdateTime)
            VALUES (@instrumentId, @name, @productClass, @exchangeId, @lastPrice, @bidPrice1, @bidVolume1, @askPrice1, @askVolume1, @lastUpdateTime)";

        command.Parameters.AddWithValue("@instrumentId", instrument.InstrumentId);
        command.Parameters.AddWithValue("@name", instrument.Name ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@productClass", instrument.ProductClass ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@exchangeId", instrument.ExchangeId ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@lastPrice", instrument.LastPrice ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@bidPrice1", instrument.BidPrice1 ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@bidVolume1", instrument.BidVolume1 ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@askPrice1", instrument.AskPrice1 ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@askVolume1", instrument.AskVolume1 ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@lastUpdateTime", instrument.LastUpdateTime.ToString("o"));

        await command.ExecuteNonQueryAsync();
    }

    public async Task<decimal?> GetLastPriceAsync(string instrumentId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT LastPrice FROM Instruments WHERE InstrumentId = @instrumentId";
        command.Parameters.AddWithValue("@instrumentId", instrumentId);

        var result = await command.ExecuteScalarAsync();
        return result == null || result == DBNull.Value ? null : Convert.ToDecimal(result);
    }

    public void Dispose()
    {
        _lockObjects.Clear();
    }
}
