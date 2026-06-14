using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Auths;
internal class UserAuthMethodProcessor(ClientContext context) :
    OnRspProcessor<RspUserAuthMethodField>(context, "查询用户认证方式")
{
    public void OnRspUserAuthMethod(CThostFtdcRspUserAuthMethodField rspUserAuthMethod, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rspUserAuthMethod, rspInfo, requestId, isLast);
    }


    public int ReqUserAuthMethod(ReqUserAuthMethodField reqUserAuthMethod)
    {
        reqUserAuthMethod.BrokerId = GetBrokerId(reqUserAuthMethod.BrokerId);
        reqUserAuthMethod.UserId = GetUserId(reqUserAuthMethod.UserId);

        return FireRequest((api, requestId) => api.ReqUserAuthMethod(reqUserAuthMethod.GetMapField(), requestId));
    }
}
