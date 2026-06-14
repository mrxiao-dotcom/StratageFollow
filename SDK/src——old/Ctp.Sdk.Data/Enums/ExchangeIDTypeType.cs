namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易所编号类型
/// </summary>
public enum ExchangeIdTypeType : byte
{
    /// <summary>
    ///上海期货交易所
    /// </summary>
    SHFE = (byte)'S',
    /// <summary>
    ///郑州商品交易所
    /// </summary>
    CZCE = (byte)'Z',
    /// <summary>
    ///大连商品交易所
    /// </summary>
    DCE = (byte)'D',
    /// <summary>
    ///中国金融期货交易所
    /// </summary>
    CFFEX = (byte)'J',
    /// <summary>
    ///上海国际能源交易中心股份有限公司
    /// </summary>
    INE = (byte)'N',
}
