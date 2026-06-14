using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Accounts;
internal class QryTradingAccountProcessor(ClientContext context) :
    OnRspProcessor<TradingAccountField>(context, "请求查询资金账户")
{
    public void OnRspQryTradingAccount(CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(tradingAccount, rspInfo, requestId, isLast);
    }

    public int ReqQryTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        qryTradingAccount.BrokerId = GetBrokerId(qryTradingAccount.BrokerId);
        qryTradingAccount.AccountId = GetUserId(qryTradingAccount.AccountId);

        return FireQryRequest((api, requestId) => api.ReqQryTradingAccount(qryTradingAccount.GetMapField(), requestId));
    }
}
