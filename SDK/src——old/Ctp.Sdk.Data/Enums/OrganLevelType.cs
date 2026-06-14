namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个机构级别类型
/// </summary>
public enum OrganLevelType : byte
{
    /// <summary>
    ///银行总行或期商总部
    /// </summary>
    HeadQuarters = (byte)'1',
    /// <summary>
    ///银行分中心或期货公司营业部
    /// </summary>
    Branch = (byte)'2',
}
