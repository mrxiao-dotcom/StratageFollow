using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 响应信息
/// </summary>
public class RspInfoField
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public RspInfoField() { }

    /// <summary>
    /// 构造函数,把struct的数据转换成field
    /// </summary>
    /// <param name="rspInfoField"></param>
    public RspInfoField(CThostFtdcRspInfoField rspInfoField)
    {
        ErrorId = rspInfoField.ErrorId;
        ErrorMsg = rspInfoField.ErrorMsg.BytesToString();
    }

    /// <summary>
    /// 判断是否成功
    /// </summary>
    /// <returns></returns>
    public bool Succeed()
    {
        return ErrorId == 0;
    }

    /// <summary>
    /// 判断是否失败
    /// </summary>
    /// <returns></returns>
    public bool Fail()
    {
        return ErrorId != 0;
    }
}
