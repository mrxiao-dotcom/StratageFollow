using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Enums;

namespace Trade.Client.Core.Processors.Auths;
internal class UserLoginProcessor(ClientContext context) :
    OnRspProcessor<RspUserLoginField>(context, "登录请求")
{
    public void OnRspUserLogin(CThostFtdcRspUserLoginField rspUserLogin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rspUserLogin, rspInfo, requestId, isLast);
    }

    protected override void OnError(RspUserLoginField? field, RspInfoField rspInfo)
    {
        _context.HandleClientStatusChanged(TradeClientStatus.LoginFail);

        _context.HandleLoginFail(rspInfo);
    }

    protected override object? OnComplete(RspUserLoginField? field)
    {
        _context.HandleClientStatusChanged(TradeClientStatus.Logined);

        if (field != null)
        {
            _context.LogInformation("[{UserId}]登录成功信息:SessionId[{SessionId}],FrontId[{FrontId}],SystemName[{SystemName}],MaxOrderRef[{MaxOrderRef}],SysVersion[{SysVersion}],TradingDay[{TradingDay}],LoginTime[{LoginTime}]",
            field.UserId,
            field.SessionId,
            field.FrontId,
            field.SystemName,
            field.MaxOrderRef,
            field.SysVersion,
            field.TradingDay,
            field.LoginTime);

            _context.HandleLoginSuccess(field);
        }

        return field;
    }

    public int ReqUserLogin()
    {
        _context.HandleClientStatusChanged(TradeClientStatus.Logining);

        return FireRequest((api, requestId) => api.ReqUserLogin(new CThostFtdcReqUserLoginField
        {
            BrokerId = _context.ClientSetting.BrokerId,
            UserId = _context.ClientSetting.UserId,
            Password = _context.ClientSetting.Password,
            UserProductInfo = _context.ClientSetting.UserProductInfo,
        }, requestId));
    }
}
