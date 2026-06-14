namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 银期转帐报文头
/// </summary>
public class TransferHeaderField
{
    /// <summary>
    /// 版本号，常量，1.0
    /// </summary>
    public string Version { get; set; } = string.Empty;
    /// <summary>
    /// 交易代码，必填
    /// </summary>
    public string TradeCode { get; set; } = string.Empty;
    /// <summary>
    /// 交易日期，必填，格式：yyyymmdd
    /// </summary>
    public string TradeDate { get; set; } = string.Empty;
    /// <summary>
    /// 交易时间，必填，格式：hhmmss
    /// </summary>
    public string TradeTime { get; set; } = string.Empty;
    /// <summary>
    /// 发起方流水号，N/A
    /// </summary>
    public string TradeSerial { get; set; } = string.Empty;
    /// <summary>
    /// 期货公司代码，必填
    /// </summary>
    public string FutureId { get; set; } = string.Empty;
    /// <summary>
    /// 银行代码，根据查询银行得到，必填
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行分中心代码，根据查询银行得到，必填
    /// </summary>
    public string BankBrchId { get; set; } = string.Empty;
    /// <summary>
    /// 操作员，N/A
    /// </summary>
    public string OperNo { get; set; } = string.Empty;
    /// <summary>
    /// 交易设备类型，N/A
    /// </summary>
    public string DeviceId { get; set; } = string.Empty;
    /// <summary>
    /// 记录数，N/A
    /// </summary>
    public string RecordNum { get; set; } = string.Empty;
    /// <summary>
    /// 会话编号，N/A
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 请求编号，N/A
    /// </summary>
    public int RequestId { get; set; }
}
