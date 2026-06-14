using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Auths;
internal class UserLogoutProcessor(ClientContext context) :
    OnRspProcessor<UserLogoutField>(context, "登出请求")
{
    public void OnRspUserLogout(CThostFtdcUserLogoutField userLogout, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(userLogout, rspInfo, requestId, isLast);
    }

    public int ReqUserLogout(UserLogoutField userLogout)
    {
        userLogout.BrokerId = GetBrokerId(userLogout.BrokerId);
        userLogout.UserId = GetUserId(userLogout.UserId);

        return FireRequest((api, requestId) => api.ReqUserLogout(userLogout.GetMapField(), requestId));
    }
}
