namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个机构类型类型
/// </summary>
public enum AmTypeType : byte
{
    /// <summary>
    ///银行
    /// </summary>
    Bank = (byte)'1',
    /// <summary>
    ///证券公司
    /// </summary>
    Securities = (byte)'2',
    /// <summary>
    ///基金公司
    /// </summary>
    Fund = (byte)'3',
    /// <summary>
    ///保险公司
    /// </summary>
    Insurance = (byte)'4',
    /// <summary>
    ///信托公司
    /// </summary>
    Trust = (byte)'5',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'9',
}
