using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 生成的图片验证码信息
/// </summary>
public class RspGenUserCaptchaField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 图片信息长度
    /// </summary>
    public int CaptchaInfoLen { get; set; }
    /// <summary>
    /// 图片信息
    /// </summary>
    public string CaptchaInfo { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public RspGenUserCaptchaField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="rspGenUserCaptcha"></param>
    public RspGenUserCaptchaField(CThostFtdcRspGenUserCaptchaField rspGenUserCaptcha)
    {
        BrokerId = rspGenUserCaptcha.BrokerId;
        UserId = rspGenUserCaptcha.UserId;
        CaptchaInfoLen = rspGenUserCaptcha.CaptchaInfoLen;
        CaptchaInfo = rspGenUserCaptcha.CaptchaInfo;
    }
}
