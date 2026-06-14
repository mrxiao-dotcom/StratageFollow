using Ctp.Sdk.Data.Enums;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;

namespace Ctp.Sdk.Data;

/// <summary>
/// 处理一些CTP数据转换的扩展方法
/// </summary>
public static class Extensions
{
    static Extensions()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    /// <summary>
    /// Marshal IntPtr to Struct
    /// </summary>
    public static T? ToStruct<T>(this IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return default;

        return Marshal.PtrToStructure<T>(ptr);
    }

    /// <summary>
    /// Marshal IntPtr to Struct
    /// </summary>
    public static object? ToStruct(this IntPtr ptr, Type type)
    {
        if (ptr == IntPtr.Zero) return default;

        return Marshal.PtrToStructure(ptr, type);
    }

    /// <summary>
    /// Marshal Struct to IntPtr
    /// </summary>
    public static IntPtr ToIntPtr<T>([DisallowNull] this T structure)
    {
        IntPtr pnt = Marshal.AllocHGlobal(Marshal.SizeOf(structure));

        Marshal.StructureToPtr(structure, pnt, false);

        return pnt;
    }

    /// <summary>
    /// CTP的字符串转换
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static string BytesToString(this byte[] bytes)
    {
        return bytes.TrimEnd().GetString();
    }

    /// <summary>
    /// 删除数组后面为0的
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static byte[] TrimEnd(this byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0) return [];

        return bytes.TakeWhile(b => b != 0).ToArray();
    }

    /// <summary>
    /// GB2312的编码
    /// </summary>
    public const string EncodingName = "GB2312";

    /// <summary>
    ///     转换成GB2312的字符串
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="encodingName"></param>
    /// <returns></returns>
    public static string GetString(this byte[] bytes, string? encodingName = null)
    {
        if (bytes == null || bytes.Length == 0) return string.Empty;

        var encoding = Encoding.GetEncoding(encodingName ?? EncodingName);

        return encoding.GetString(bytes);
    }

    /// <summary>
    /// 兼容不同版本的属性选择
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="reserve"></param>
    /// <param name="newProperty"></param>
    /// <returns></returns>
    public static string PropertySelected(this TradeVersion tradeVersion, string reserve, string newProperty)
    {
        return tradeVersion == TradeVersion.RohonReal ? reserve : newProperty;
    }

    /// <summary>
    /// 组合开平数组转换成字符串
    /// </summary>
    /// <param name="offsetFlags"></param>
    /// <returns></returns>
    public static string ToMapString(this OffsetFlagType[] offsetFlags)
        => string.Join("", offsetFlags.Select(x => (char)x));

    /// <summary>
    /// 组合开平字符串转换成数组
    /// </summary>
    /// <param name="combOffsetFlag"></param>
    /// <returns></returns>
    public static OffsetFlagType[] ToMapOffsetFlags(this string combOffsetFlag)
        => combOffsetFlag.Select(of => (OffsetFlagType)of).ToArray();

    /// <summary>
    /// 组合投机套保标志类型数组转换成字符串
    /// </summary>
    /// <param name="hedgeFlags"></param>
    /// <returns></returns>
    public static string ToMapString(this HedgeFlagType[] hedgeFlags)
        => string.Join("", hedgeFlags.Select(x => (char)x));

    /// <summary>
    /// 组合投机套保标志类型字符串转换成数组
    /// </summary>
    /// <param name="combHedgeFlag"></param>
    /// <returns></returns>
    public static HedgeFlagType[] ToMapHedgeFlags(this string combHedgeFlag)
        => combHedgeFlag.Select(of => (HedgeFlagType)of).ToArray();
}
