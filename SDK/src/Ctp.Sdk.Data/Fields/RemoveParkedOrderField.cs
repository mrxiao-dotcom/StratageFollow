using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 删除预埋单
/// </summary>
public class RemoveParkedOrderField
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
    /// 预埋报单编号
    /// </summary>
    public string ParkedOrderId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>删除预埋单字段</returns>
    public CThostFtdcRemoveParkedOrderField GetMapField()
    {
        return new CThostFtdcRemoveParkedOrderField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ParkedOrderId = ParkedOrderId,
            InvestUnitId = InvestUnitId
        };
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RemoveParkedOrderField()
    {
    }

    /// <summary>
    /// 从CThostFtdc结构体创建实例
    /// </summary>
    /// <param name="field">删除预埋单字段</param>
    public RemoveParkedOrderField(CThostFtdcRemoveParkedOrderField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ParkedOrderId = field.ParkedOrderId;
        InvestUnitId = field.InvestUnitId;
    }
}
