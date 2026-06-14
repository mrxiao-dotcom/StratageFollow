using System.Reflection;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Trade;

/// <summary>
/// 说明：pRspInfo的回调定义为IntPtr,是因为如果回调是0的话，会报错
///	上期技术地址 http://www.sfit.com.cn/
///	上期地址已经失效，最新的文档地址如下：https://www.simnow.com.cn/static/apiDownload.action
///	期货交易数据交换协议 http://www.cfachina.org//governmentrules/industrystandard/202102/P020210208539555907744.pdf
/// </summary>
public static class Interop
{
    private static bool HasSetLibPath = false;

    /// <summary>
    /// 设置读取CTP封装dll的路径
    /// </summary>
    /// <exception cref="NullReferenceException"></exception>
    public static void SetLibPath()
    {
        if (HasSetLibPath) return;

        HasSetLibPath = true;

        NativeLibrary.SetDllImportResolver(typeof(Interop).Assembly, MapAndLoad);

        static IntPtr MapAndLoad(string libraryName, Assembly assembly, DllImportSearchPath? dllImportSearchPath)
        {
            var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new NullReferenceException();

            var dir = Path.Combine(assemblyDirectory, "runtimes");

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                dir = Path.Combine(dir, Environment.Is64BitProcess ? "win-x64" : "win-x86");
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                libraryName = $"lib{libraryName}.so";

                dir = Path.Combine(dir, Environment.Is64BitProcess ? "linux-x64" : "linux-x86");

                //docker或者liunx上配置环境变量
                //LD_LIBRARY_PATH = LD_LIBRARY_PATH:/app/bin/Debug/net8.0/runtimes/linux-x64/native/
            }

            var libraryPath = Path.Combine(dir, "native", libraryName);

            return NativeLibrary.Load(libraryPath, assembly, dllImportSearchPath);
        }
    }


    /// <summary>
    ///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnFrontConnectedHandler();

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    /// <param name="nReason">
    /// 错误原因
    ///        0x1001 网络读失败
    ///        0x1002 网络写失败
    ///        0x2001 接收心跳超时
    ///        0x2002 发送心跳失败
    ///        0x2003 收到错误报文
    /// </param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnFrontDisconnectedHandler(int nReason);

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    /// <param name="nTimeLapse">距离上次接收报文的时间</param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnHeartBeatWarningHandler(int nTimeLapse);

    /// <summary>
    /// OnRspError响应事件
    /// </summary>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnRspErrorHandler(IntPtr pRspInfo, int nRequestID, [MarshalAs(UnmanagedType.U1)] bool bIsLast);

    /// <summary>
    /// OnRsp的响应事件
    /// </summary>
    /// <param name="methodName"></param>
    /// <param name="pField"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnRspHandler(string methodName, IntPtr pField, IntPtr pRspInfo, int nRequestID, [MarshalAs(UnmanagedType.U1)] bool bIsLast);

    /// <summary>
    /// OnRspQry的响应事件
    /// </summary>
    /// <param name="methodName"></param>
    /// <param name="pField"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnRspQryHandler(string methodName, IntPtr pField, IntPtr pRspInfo, int nRequestID, [MarshalAs(UnmanagedType.U1)] bool bIsLast);

    /// <summary>
    /// OnRtn通知事件
    /// </summary>
    /// <param name="methodName"></param>
    /// <param name="pField"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnRtnHandler(string methodName, IntPtr pField);

    /// <summary>
    /// OnErrRtn通知事件
    /// </summary>
    /// <param name="methodName"></param>
    /// <param name="pField"></param>
    /// <param name="pRspInfo"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void OnErrRtnHandler(string methodName, IntPtr pField, IntPtr pRspInfo);

}
