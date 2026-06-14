using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// 组合保证金套餐
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSPBMPortfDefinitionField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 组合保证金套餐代码
    /// </summary>
	public int PortfolioDefId;
    /// <summary>
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProdFamilyCode;
    /// <summary>
    /// 是否启用SPBM
    /// </summary>
    public int IsSPBM;
}
