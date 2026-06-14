namespace Ctp.Sdk.Data.Enums;
/// <summary>
/// 私有流重传方式 
/// </summary>
public enum ResumeType
{
    /// <summary>
    /// 从本交易日开始重传
    /// </summary>
    Restart = 0,
    /// <summary>
    /// 从上次收到的续传
    /// </summary>
    Resume,
    /// <summary>
    /// 只传送登录后私有流的内容
    /// </summary>
    Quick,
    /// <summary>
    /// 取消订阅公共流
    /// </summary>
    None
};
