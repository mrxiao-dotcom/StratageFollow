namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个配置类型类型
/// </summary>
public enum RightParamTypeType : byte
{
    /// <summary>
    ///休眠户
    /// </summary>
    Freeze = (byte)'1',
    /// <summary>
    ///激活休眠户
    /// </summary>
    FreezeActive = (byte)'2',
    /// <summary>
    ///开仓权限限制
    /// </summary>
    OpenLimit = (byte)'3',
    /// <summary>
    ///解除开仓权限限制
    /// </summary>
    RelieveOpenLimit = (byte)'4',
}
