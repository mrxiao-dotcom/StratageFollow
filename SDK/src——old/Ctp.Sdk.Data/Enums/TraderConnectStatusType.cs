namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易所交易员连接状态类型
/// </summary>
public enum TraderConnectStatusType : byte
{
    /// <summary>
    ///没有任何连接
    /// </summary>
    NotConnected = (byte)'1',
    /// <summary>
    ///已经连接
    /// </summary>
    Connected = (byte)'2',
    /// <summary>
    ///已经发出合约查询请求
    /// </summary>
    QryInstrumentSent = (byte)'3',
    /// <summary>
    ///订阅私有流
    /// </summary>
    SubPrivateFlow = (byte)'4',
}
