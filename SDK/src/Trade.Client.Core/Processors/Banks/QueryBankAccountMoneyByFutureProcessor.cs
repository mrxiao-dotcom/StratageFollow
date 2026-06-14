using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class QueryBankAccountMoneyByFutureProcessor(ClientContext context) :
    OnRspQryListResultProcessor<ReqQueryAccountField>(context, "期货发起查询银行账户资金请求")
{
    public void OnRtnQueryBankBalanceByFuture(CThostFtdcNotifyQueryAccountField notifyQueryAccount)
    {
        _context.LogInformation("期货发起查询银行余额通知：{BankAccount}",
             notifyQueryAccount.BankAccount);
    }

    public void OnRspQueryBankAccountMoneyByFuture(CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(reqQueryAccount, rspInfo, requestId, isLast);
    }

    public int ReqQueryBankAccountMoneyByFuture(ReqQueryAccountField reqQueryAccount)
    {
        reqQueryAccount.BrokerId = GetBrokerId(reqQueryAccount.BrokerId);
        reqQueryAccount.AccountId = GetUserId(reqQueryAccount.AccountId);

        return FireRequest((api, requestId) => api.ReqQueryBankAccountMoneyByFuture(reqQueryAccount.GetMapField(), requestId));
    }
}