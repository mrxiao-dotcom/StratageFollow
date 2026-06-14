using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class FromFutureToBankByFutureProcessor(ClientContext context) :
    OnRspProcessor<ReqTransferField>(context, "期货发起期货资金转银行请求")
{
    public void OnRtnFromFutureToBankByFuture(CThostFtdcRspTransferField rspTransfer)
    {
        _context.LogInformation("期货发起期货资金转银行通知：{TradeAmount},{BankAccount}",
             rspTransfer.TradeAmount, rspTransfer.BankAccount);
    }

    public void OnRspFromFutureToBankByFuture(CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(reqTransfer, rspInfo, requestId, isLast);
    }

    public int ReqFromFutureToBankByFuture(ReqTransferField reqTransfer)
    {
        reqTransfer.BrokerId = GetBrokerId(reqTransfer.BrokerId);
        reqTransfer.AccountId = GetUserId(reqTransfer.AccountId);

        return FireRequest((api, requestId) => api.ReqFromFutureToBankByFuture(reqTransfer.GetMapField(), requestId));
    }
}