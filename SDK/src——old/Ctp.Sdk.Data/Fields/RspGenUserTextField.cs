using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 短信验证码生成的回复
/// </summary>
public class RspGenUserTextField
{
    /// <summary>
    /// 短信验证码序号
    /// </summary>
    public int UserTextSeq { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RspGenUserTextField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="rspGenUserText"></param>
    public RspGenUserTextField(CThostFtdcRspGenUserTextField rspGenUserText)
    {
        UserTextSeq = rspGenUserText.UserTextSeq;
    }
}
