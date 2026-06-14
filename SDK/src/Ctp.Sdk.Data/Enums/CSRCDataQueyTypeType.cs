namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个上报数据查询类型类型
/// </summary>
public enum CSRCDataQueyTypeType : byte
{
    /// <summary>
    ///查询当前交易日报送的数据
    /// </summary>
    Current = (byte)'0',
    /// <summary>
    ///查询历史报送的代理经纪公司的数据
    /// </summary>
    History = (byte)'1',
}
