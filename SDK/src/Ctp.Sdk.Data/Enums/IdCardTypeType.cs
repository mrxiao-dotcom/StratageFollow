namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个证件类型类型
/// </summary>
public enum IdCardTypeType : byte
{
    /// <summary>
    ///组织机构代码
    /// </summary>
    EId = (byte)'0',
    /// <summary>
    ///中国公民身份证
    /// </summary>
    IdCard = (byte)'1',
    /// <summary>
    ///军官证
    /// </summary>
    OfficerIdCard = (byte)'2',
    /// <summary>
    ///警官证
    /// </summary>
    PoliceIdCard = (byte)'3',
    /// <summary>
    ///士兵证
    /// </summary>
    SoldierIdCard = (byte)'4',
    /// <summary>
    ///户口簿
    /// </summary>
    HouseholdRegister = (byte)'5',
    /// <summary>
    ///护照
    /// </summary>
    Passport = (byte)'6',
    /// <summary>
    ///台胞证
    /// </summary>
    TaiwanCompatriotIdCard = (byte)'7',
    /// <summary>
    ///回乡证
    /// </summary>
    HomeComingCard = (byte)'8',
    /// <summary>
    ///营业执照号
    /// </summary>
    LicenseNo = (byte)'9',
    /// <summary>
    ///税务登记号/当地纳税Id
    /// </summary>
    TaxNo = (byte)'A',
    /// <summary>
    ///港澳居民来往内地通行证
    /// </summary>
    HMMainlandTravelPermit = (byte)'B',
    /// <summary>
    ///台湾居民来往大陆通行证
    /// </summary>
    TwMainlandTravelPermit = (byte)'C',
    /// <summary>
    ///驾照
    /// </summary>
    DrivingLicense = (byte)'D',
    /// <summary>
    ///当地社保Id
    /// </summary>
    SocialId = (byte)'F',
    /// <summary>
    ///当地身份证
    /// </summary>
    LocalId = (byte)'G',
    /// <summary>
    ///商业登记证
    /// </summary>
    BusinessRegistration = (byte)'H',
    /// <summary>
    ///港澳永久性居民身份证
    /// </summary>
    HKMCIdCard = (byte)'I',
    /// <summary>
    ///人行开户许可证
    /// </summary>
    AccountsPermits = (byte)'J',
    /// <summary>
    ///外国人永久居留证
    /// </summary>
    FrgPrmtRdCard = (byte)'K',
    /// <summary>
    ///资管产品备案函
    /// </summary>
    CptMngPrdLetter = (byte)'L',
    /// <summary>
    ///其他证件
    /// </summary>
    OtherCard = (byte)'x',
}
