namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易所连接状态类型
/// </summary>
public enum ExchangeConnectStatusType : byte
{
    /// <summary>
    ///没有任何连接
    /// </summary>
    NoConnection = (byte)'1',
    /// <summary>
    ///已经发出合约查询请求
    /// </summary>
    QryInstrumentSent = (byte)'2',
    /// <summary>
    ///已经获取信息
    /// </summary>
    GotInformation = (byte)'9',
}
