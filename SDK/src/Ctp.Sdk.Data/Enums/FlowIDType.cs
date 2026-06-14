namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个流程Id类型
/// </summary>
public enum FlowIdType : byte
{
    /// <summary>
    ///投资者对应投资者组设置
    /// </summary>
    InvestorGroupFlow = (byte)'1',
    /// <summary>
    ///投资者手续费率设置
    /// </summary>
    InvestorRate = (byte)'2',
    /// <summary>
    ///投资者手续费率模板关系设置
    /// </summary>
    InvestorCommRateModel = (byte)'3',
}
