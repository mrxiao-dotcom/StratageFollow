using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 删除预埋撤单
/// </summary>
public class RemoveParkedOrderActionField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 预埋撤单编号
    /// </summary>
    public string ParkedOrderActionId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>删除预埋撤单字段</returns>
    public CThostFtdcRemoveParkedOrderActionField GetMapField()
    {
        return new CThostFtdcRemoveParkedOrderActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ParkedOrderActionId = ParkedOrderActionId,
            InvestUnitId = InvestUnitId
        };
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RemoveParkedOrderActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdc结构体创建实例
    /// </summary>
    /// <param name="field">删除预埋撤单字段</param>
    public RemoveParkedOrderActionField(CThostFtdcRemoveParkedOrderActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ParkedOrderActionId = field.ParkedOrderActionId;
        InvestUnitId = field.InvestUnitId;
    }
}
