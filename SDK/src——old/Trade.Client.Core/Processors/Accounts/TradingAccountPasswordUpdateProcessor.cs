using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Accounts;
internal class TradingAccountPasswordUpdateProcessor(ClientContext context) :
    OnRspProcessor<TradingAccountPasswordUpdateField>(context, "资金账户口令更新请求")
{
    public void OnRspTradingAccountPasswordUpdate(CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(tradingAccountPasswordUpdate, rspInfo, requestId, isLast);
    }

    public int ReqTradingAccountPasswordUpdate(TradingAccountPasswordUpdateField tradingAccountPasswordUpdate)
    {
        tradingAccountPasswordUpdate.BrokerId = GetBrokerId(tradingAccountPasswordUpdate.BrokerId);
        tradingAccountPasswordUpdate.AccountId = GetUserId(tradingAccountPasswordUpdate.AccountId);

        return FireRequest((api, requestId) => api.ReqTradingAccountPasswordUpdate(tradingAccountPasswordUpdate.GetMapField(), requestId));
    }
}
