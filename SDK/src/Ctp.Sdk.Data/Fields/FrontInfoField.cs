using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 前置信息
/// </summary>
public class FrontInfoField
{
    /// <summary>
    /// 前置地址
    /// </summary>
    public string FrontAddr { get; set; } = string.Empty;
    /// <summary>
    /// 查询流控
    /// </summary>
    public int QryFreq { get; set; }
    /// <summary>
    /// FTD流控
    /// </summary>
    public int FTDPkgFreq { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public FrontInfoField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="frontInfoField"></param>
    public FrontInfoField(CThostFtdcFrontInfoField frontInfoField)
    {
        FrontAddr = frontInfoField.FrontAddr;
        QryFreq = frontInfoField.QryFreq;
        FTDPkgFreq = frontInfoField.FTDPkgFreq;
    }
}
