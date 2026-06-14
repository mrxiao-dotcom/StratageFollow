using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Enums;

namespace Trade.Client.Core.Processors.Auths;
internal class AuthenticateProcessor(ClientContext context) :
    OnRspProcessor<RspAuthenticateField>(context, "客户端认证")
{
    public void OnRspAuthenticate(CThostFtdcRspAuthenticateField rspAuthenticateField, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rspAuthenticateField, rspInfo, requestId, isLast);
    }

    protected override void OnError(RspAuthenticateField? field, RspInfoField rspInfo)
    {
        _context.HandleClientStatusChanged(TradeClientStatus.AuthenticateFail);

        _context.HandleLoginFail(rspInfo);
    }

    protected override object? OnComplete(RspAuthenticateField? field)
    {
        _context.HandleClientStatusChanged(TradeClientStatus.Authenticated);

        if (field != null)
        {
            _context.LogInformation("认证信息:BrokerId[{BrokerId}],UserId[{UserId}],AppId[{AppId}],AppType[{AppType}]",
            field.BrokerId,
            field.UserId,
            field.AppId,
            field.AppType);
        }

        return field;
    }

    public int ReqAuthenticate()
    {
        _context.HandleClientStatusChanged(TradeClientStatus.Authenticating);

        return FireRequest((api, requestId) => api.ReqAuthenticate(new CThostFtdcReqAuthenticateField
        {
            BrokerId = _context.ClientSetting.BrokerId,
            UserId = _context.ClientSetting.UserId,
            AuthCode = _context.ClientSetting.AuthCode,
            AppId = _context.ClientSetting.AppId,
            UserProductInfo = _context.ClientSetting.UserProductInfo,
        }, requestId));
    }
}
