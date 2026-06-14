using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Enums;
using Trade.Client.Core.Extensions;
using Trade.Client.Core.Processors.Auths;

namespace Trade.Client.Core.Processors;

/// <summary>
/// 认证相关的响应和操作
/// </summary>
/// <param name="context"></param>
internal class AuthProcessor(ClientContext context)
{
    private readonly AuthenticateProcessor _authenticateProcessor = new(context);
    private readonly UserLoginProcessor _userLoginProcessor = new(context);
    private readonly UserLogoutProcessor _userLogoutProcessor = new(context);
    private readonly UserAuthMethodProcessor _userAuthMethodProcessor = new(context);
    private readonly GenUserCaptchaProcessor _genUserCaptchaProcessor = new(context);
    private readonly GenUserTextProcessor _genUserTextProcessor = new(context);

    public void OnFrontConnected()
    {
        context.HandleClientStatusChanged(TradeClientStatus.Connected);

        context.LogInformation("成功连接");

        if (context.ClientSetting.IgnoreAuth)
        {
            _userLoginProcessor.ReqUserLogin();
        }
        else
        {
            _authenticateProcessor.ReqAuthenticate();
        }
    }

    public void OnFrontDisconnected(int reason)
    {
        context.HandleClientStatusChanged(TradeClientStatus.Disconnected);

        context.LogInformation("断开连接:{Reason},{ErrorMsg}", reason, reason.GetErrorMsg());
    }

    public void OnHeartBeatWarning(int timeLapse)
    {
        context.HandleClientStatusChanged(TradeClientStatus.TimeOut);

        context.LogInformation("心跳超时[{timeLapse}]", timeLapse);
    }

    public void OnRspAuthenticate(CThostFtdcRspAuthenticateField rspAuthenticateField, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authenticateProcessor.OnRspAuthenticate(rspAuthenticateField, rspInfo, requestId, isLast);

        if (context.TradeClientStatus == TradeClientStatus.Authenticated)
        {
            _userLoginProcessor.ReqUserLogin();
        }
    }

    public void OnRspUserLogin(CThostFtdcRspUserLoginField rspUserLogin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _userLoginProcessor.OnRspUserLogin(rspUserLogin, rspInfo, requestId, isLast);
    }

    public int ReqUserLogout(UserLogoutField userLogout)
    {
        return _userLogoutProcessor.ReqUserLogout(userLogout);
    }

    public void OnRspUserLogout(CThostFtdcUserLogoutField userLogout, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        context.HandleClientStatusChanged(TradeClientStatus.Logout);

        _userLogoutProcessor.OnRspUserLogout(userLogout, rspInfo, requestId, isLast);
    }

    public int ReqUserAuthMethod(ReqUserAuthMethodField reqUserAuthMethod)
    {
        return _userAuthMethodProcessor.ReqUserAuthMethod(reqUserAuthMethod);
    }

    public void OnRspUserAuthMethod(CThostFtdcRspUserAuthMethodField rspUserAuthMethod, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _userAuthMethodProcessor.OnRspUserAuthMethod(rspUserAuthMethod, rspInfo, requestId, isLast);
    }

    public int ReqGenUserCaptcha(ReqGenUserCaptchaField reqGenUserCaptcha)
    {
        return _genUserCaptchaProcessor.ReqGenUserCaptcha(reqGenUserCaptcha);
    }

    public void OnRspGenUserCaptcha(CThostFtdcRspGenUserCaptchaField rspGenUserCaptcha, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _genUserCaptchaProcessor.OnRspGenUserCaptcha(rspGenUserCaptcha, rspInfo, requestId, isLast);
    }

    public int ReqGenUserText(ReqGenUserTextField reqGenUserText)
    {
        return _genUserTextProcessor.ReqGenUserText(reqGenUserText);
    }

    public void OnRspGenUserText(CThostFtdcRspGenUserTextField rspGenUserText, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _genUserTextProcessor.OnRspGenUserText(rspGenUserText, rspInfo, requestId, isLast);
    }

    public bool Start()
    {
        if (context.TradeClientStatus != TradeClientStatus.None)
        {
            context.LogInformation("重复实例化");
            return false;
        }

        context.HandleClientStatusChanged(TradeClientStatus.Connecting);

        context.TradeApi.Create();
        context.TradeApi.SubscribePublicTopic(ResumeType.Restart);
        context.TradeApi.SubscribePrivateTopic(ResumeType.Restart);

        context.TradeApi.RegisterFront(context.ClientSetting.FrontAddress);
        context.TradeApi.Init();

        return true;
    }

    public bool Stop()
    {
        if (context.TradeClientStatus == TradeClientStatus.None)
            return false;

        context.LogInformation("停止删除接口实例");

        context.HandleClientStatusChanged(TradeClientStatus.None);

        context.TradeApi.Delete();

        return true;
    }

    public bool HasLogined()
    {
        return context.TradeClientStatus == TradeClientStatus.Logined;
    }
}