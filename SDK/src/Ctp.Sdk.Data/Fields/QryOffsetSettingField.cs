using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询对冲设置
/// </summary>
public class QryOffsetSettingField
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
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 对冲类型
    /// </summary>
    public OffsetTypeType OffsetType { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public QryOffsetSettingField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcQryOffsetSettingField结构体</param>
    public QryOffsetSettingField(CThostFtdcQryOffsetSettingField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ProductId = field.ProductId;
        OffsetType = field.OffsetType;
    }

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryOffsetSettingField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryOffsetSettingField对象</returns>
    public CThostFtdcQryOffsetSettingField GetMapField()
    {
        return new CThostFtdcQryOffsetSettingField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ProductId = ProductId,
            OffsetType = OffsetType
        };
    }
} 