using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Accounts;
internal class UserPasswordUpdateProcessor(ClientContext context) :
    OnRspProcessor<UserPasswordUpdateField>(context, "用户口令更新请求")
{
    public void OnRspUserPasswordUpdate(CThostFtdcUserPasswordUpdateField userPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(userPasswordUpdate, rspInfo, requestId, isLast);
    }

    public int ReqUserPasswordUpdate(UserPasswordUpdateField userPasswordUpdate)
    {
        userPasswordUpdate.BrokerId = GetBrokerId(userPasswordUpdate.BrokerId);
        userPasswordUpdate.UserId = GetUserId(userPasswordUpdate.UserId);

        return FireRequest((api, requestId) => api.ReqUserPasswordUpdate(userPasswordUpdate.GetMapField(), requestId));
    }
}
