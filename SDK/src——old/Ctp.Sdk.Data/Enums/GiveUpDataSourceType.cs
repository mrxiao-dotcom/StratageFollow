namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个放弃执行申请数据来源类型
/// </summary>
public enum GiveUpDataSourceType : byte
{
    /// <summary>
    ///系统生成
    /// </summary>
    Gen = (byte)'0',
    /// <summary>
    ///手工添加
    /// </summary>
    Hand = (byte)'1',
}
