using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using StrategyFollow.Models;

namespace StrategyFollow.Services.Config;

/// <summary>
/// CTP 连接配置组管理服务
/// </summary>
public class CtpProfileService
{
    private readonly string _connectionString;
    private readonly ILogger<CtpProfileService> _logger;

    public CtpProfileService(string connectionString, ILogger<CtpProfileService> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有配置组
    /// </summary>
    public async Task<List<CtpProfile>> GetAllProfilesAsync()
    {
        var profiles = new List<CtpProfile>();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM CtpProfiles ORDER BY IsDefault DESC, Id ASC";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            profiles.Add(ReadProfile(reader));
        }

        return profiles;
    }

    /// <summary>
    /// 获取默认配置组
    /// </summary>
    public async Task<CtpProfile?> GetDefaultProfileAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM CtpProfiles WHERE IsDefault = 1 LIMIT 1";

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ReadProfile(reader);
        }

        return null;
    }

    /// <summary>
    /// 根据 ID 获取配置组
    /// </summary>
    public async Task<CtpProfile?> GetProfileByIdAsync(int id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM CtpProfiles WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ReadProfile(reader);
        }

        return null;
    }

    /// <summary>
    /// 保存配置组（新增或更新）
    /// </summary>
    public async Task<int> SaveProfileAsync(CtpProfile profile)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        if (profile.Id == 0)
        {
            // 新增
            if (profile.IsDefault)
            {
                await ClearDefaultFlagAsync(connection);
            }

            await using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO CtpProfiles (Name, IsDefault, BrokerId, UserId, Password, AppId, AuthCode,
                    UserProductInfo, TradeAddress, MdAddress, CreatedAt, Remark)
                VALUES (@Name, @IsDefault, @BrokerId, @UserId, @Password, @AppId, @AuthCode,
                    @UserProductInfo, @TradeAddress, @MdAddress, @CreatedAt, @Remark);
                SELECT last_insert_rowid();";

            AddProfileParameters(cmd, profile);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
        else
        {
            // 更新
            if (profile.IsDefault)
            {
                await ClearDefaultFlagAsync(connection);
            }

            await using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE CtpProfiles SET
                    Name = @Name,
                    IsDefault = @IsDefault,
                    BrokerId = @BrokerId,
                    UserId = @UserId,
                    Password = @Password,
                    AppId = @AppId,
                    AuthCode = @AuthCode,
                    UserProductInfo = @UserProductInfo,
                    TradeAddress = @TradeAddress,
                    MdAddress = @MdAddress,
                    UpdatedAt = @UpdatedAt,
                    Remark = @Remark
                WHERE Id = @Id";

            AddProfileParameters(cmd, profile);
            cmd.Parameters.AddWithValue("@Id", profile.Id);
            cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("o"));
            await cmd.ExecuteNonQueryAsync();
            return profile.Id;
        }
    }

    /// <summary>
    /// 删除配置组
    /// </summary>
    public async Task<bool> DeleteProfileAsync(int id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM CtpProfiles WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Id", id);

        var affected = await cmd.ExecuteNonQueryAsync();
        return affected > 0;
    }

    /// <summary>
    /// 设置默认配置组
    /// </summary>
    public async Task SetDefaultProfileAsync(int id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var clearCmd = connection.CreateCommand();
        clearCmd.CommandText = "UPDATE CtpProfiles SET IsDefault = 0";
        await clearCmd.ExecuteNonQueryAsync();

        await using var setCmd = connection.CreateCommand();
        setCmd.CommandText = "UPDATE CtpProfiles SET IsDefault = 1 WHERE Id = @Id";
        setCmd.Parameters.AddWithValue("@Id", id);
        await setCmd.ExecuteNonQueryAsync();

        _logger.LogInformation("已设置配置组 {Id} 为默认", id);
    }

    /// <summary>
    /// 获取默认配置组，如果没有则创建两套默认配置
    /// </summary>
    public async Task<CtpProfile> GetOrCreateDefaultProfileAsync()
    {
        var profiles = await GetAllProfilesAsync();
        
        if (profiles.Count == 0)
        {
            // 创建 SimNow 7x24 配置
            var profile7x24 = new CtpProfile
            {
                Name = "SimNow 7x24",
                IsDefault = true,
                BrokerId = "9999",
                AppId = "simnow_client_test",
                AuthCode = "0000000000000000",
                UserProductInfo = "CTPApp",
                TradeAddress = "tcp://218.202.237.33:10202",  // 移动 7x24 交易
                MdAddress = "tcp://218.202.237.33:10203"     // 移动 7x24 行情
            };
            profile7x24.Id = await SaveProfileAsync(profile7x24);
            
            // 创建 SimNow 普通配置
            var profileNormal = new CtpProfile
            {
                Name = "SimNow 普通",
                IsDefault = false,
                BrokerId = "9999",
                AppId = "simnow_client_test",
                AuthCode = "0000000000000000",
                UserProductInfo = "CTPApp",
                TradeAddress = "tcp://180.168.146.187:10131", // 电信交易
                MdAddress = "tcp://180.168.146.187:10211"      // 电信行情
            };
            profileNormal.Id = await SaveProfileAsync(profileNormal);
            
            _logger.LogInformation("已创建默认配置组: SimNow 7x24 和 SimNow 普通");
            return profile7x24;
        }
        
        // 返回默认配置
        return profiles.FirstOrDefault(p => p.IsDefault) ?? profiles.First();
    }

    /// <summary>
    /// 检查是否需要初始化默认配置（数据库为空时）
    /// </summary>
    public async Task EnsureDefaultProfilesAsync()
    {
        await GetOrCreateDefaultProfileAsync();
    }

    private async Task ClearDefaultFlagAsync(SqliteConnection connection)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE CtpProfiles SET IsDefault = 0";
        await cmd.ExecuteNonQueryAsync();
    }

    private static void AddProfileParameters(SqliteCommand cmd, CtpProfile profile)
    {
        cmd.Parameters.AddWithValue("@Name", profile.Name);
        cmd.Parameters.AddWithValue("@IsDefault", profile.IsDefault ? 1 : 0);
        cmd.Parameters.AddWithValue("@BrokerId", profile.BrokerId);
        cmd.Parameters.AddWithValue("@UserId", profile.UserId);
        cmd.Parameters.AddWithValue("@Password", profile.Password);
        cmd.Parameters.AddWithValue("@AppId", profile.AppId);
        cmd.Parameters.AddWithValue("@AuthCode", profile.AuthCode);
        cmd.Parameters.AddWithValue("@UserProductInfo", profile.UserProductInfo);
        cmd.Parameters.AddWithValue("@TradeAddress", profile.TradeAddress);
        cmd.Parameters.AddWithValue("@MdAddress", profile.MdAddress);
        cmd.Parameters.AddWithValue("@CreatedAt", profile.CreatedAt.ToString("o"));
        cmd.Parameters.AddWithValue("@Remark", profile.Remark ?? (object)DBNull.Value);
    }

    private static CtpProfile ReadProfile(SqliteDataReader reader)
    {
        return new CtpProfile
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            IsDefault = reader.GetInt32(reader.GetOrdinal("IsDefault")) == 1,
            BrokerId = reader.GetString(reader.GetOrdinal("BrokerId")),
            UserId = reader.GetString(reader.GetOrdinal("UserId")),
            Password = reader.GetString(reader.GetOrdinal("Password")),
            AppId = reader.GetString(reader.GetOrdinal("AppId")),
            AuthCode = reader.GetString(reader.GetOrdinal("AuthCode")),
            UserProductInfo = reader.GetString(reader.GetOrdinal("UserProductInfo")),
            TradeAddress = reader.GetString(reader.GetOrdinal("TradeAddress")),
            MdAddress = reader.GetString(reader.GetOrdinal("MdAddress")),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : DateTime.Parse(reader.GetString(reader.GetOrdinal("UpdatedAt"))),
            Remark = reader.IsDBNull(reader.GetOrdinal("Remark")) ? null : reader.GetString(reader.GetOrdinal("Remark"))
        };
    }
}
