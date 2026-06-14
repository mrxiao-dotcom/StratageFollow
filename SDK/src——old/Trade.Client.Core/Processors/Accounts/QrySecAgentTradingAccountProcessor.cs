using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Accounts;
internal class QrySecAgentTradingAccountProcessor(ClientContext context) :
    OnRspProcessor<TradingAccountField>(context, "二级代理账户资金查询请求")
{
    public void OnRspQrySecAgentTradingAccount(CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(tradingAccount, rspInfo, requestId, isLast);
    }


    public int ReqQrySecAgentTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        qryTradingAccount.BrokerId = GetBrokerId(qryTradingAccount.BrokerId);
        qryTradingAccount.InvestorId = GetUserId(qryTradingAccount.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQrySecAgentTradingAccount(qryTradingAccount.GetMapField(), requestId));
    }
}