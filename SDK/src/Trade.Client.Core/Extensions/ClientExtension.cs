using Trade.Client.Core.Settings;

namespace Trade.Client.Core.Extensions;

/// <summary>
/// 客户端的扩展
/// </summary>
public static class ClientExtension
{
    /// <summary>
    /// 获取流文件夹的路径
    /// 如果文件夹不存在则创建
    /// </summary>
    /// <param name="ctpSetting"></param>
    /// <returns></returns>
    public static string GetFlowPath(this ClientSetting ctpSetting)
    {
        // ✅ 使用应用程序目录的绝对路径，避免权限问题
        string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string flowPath = Path.Combine(appDirectory, "flow", $"{ctpSetting.BrokerId}_{ctpSetting.UserId}");

        if (!Directory.Exists(flowPath))
        {
            Directory.CreateDirectory(flowPath);
        }

        return flowPath;
    }

    /// <summary>
    ///  错误代码转换成错误信息
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public static string GetErrorMsg(this int reason) => reason switch
    {
        0x1001 => "网络读失败",
        0x1002 => "网络写失败",
        0x2001 => "接收心跳超时",
        0x2002 => "发送心跳失败",
        0x2003 => "收到错误报文",
        _ => throw new NotImplementedException(),
    };
}
