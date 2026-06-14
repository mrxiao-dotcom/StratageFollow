namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个证件类型类型
/// </summary>
public enum CertificationTypeType : byte
{
    /// <summary>
    ///身份证
    /// </summary>
    IdCard = (byte)'0',
    /// <summary>
    ///护照
    /// </summary>
    Passport = (byte)'1',
    /// <summary>
    ///军官证
    /// </summary>
    OfficerIdCard = (byte)'2',
    /// <summary>
    ///士兵证
    /// </summary>
    SoldierIdCard = (byte)'3',
    /// <summary>
    ///回乡证
    /// </summary>
    HomeComingCard = (byte)'4',
    /// <summary>
    ///户口簿
    /// </summary>
    HouseholdRegister = (byte)'5',
    /// <summary>
    ///营业执照号
    /// </summary>
    LicenseNo = (byte)'6',
    /// <summary>
    ///组织机构代码证
    /// </summary>
    InstitutionCodeCard = (byte)'7',
    /// <summary>
    ///临时营业执照号
    /// </summary>
    TempLicenseNo = (byte)'8',
    /// <summary>
    ///民办非企业登记证书
    /// </summary>
    NoEnterpriseLicenseNo = (byte)'9',
    /// <summary>
    ///其他证件
    /// </summary>
    OtherCard = (byte)'x',
    /// <summary>
    ///主管部门批文
    /// </summary>
    SuperDepAgree = (byte)'a',
}
