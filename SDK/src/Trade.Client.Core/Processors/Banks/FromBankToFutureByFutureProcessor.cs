using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class FromBankToFutureByFutureProcessor(ClientContext context) :
    OnRspProcessor<ReqTransferField>(context, "期货发起银行资金转期货请求")
{
    public void OnRtnFromBankToFutureByFuture(CThostFtdcRspTransferField rspTransfer)
    {
        _context.LogInformation("期货发起银行资金转期货通知：{TradeAmount},{BankAccount}",
             rspTransfer.TradeAmount, rspTransfer.BankAccount);
    }

    public void OnRspFromBankToFutureByFuture(CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(reqTransfer, rspInfo, requestId, isLast);
    }

    public int ReqFromBankToFutureByFuture(ReqTransferField reqTransfer)
    {
        reqTransfer.BrokerId = GetBrokerId(reqTransfer.BrokerId);
        reqTransfer.AccountId = GetUserId(reqTransfer.AccountId);
        reqTransfer.UserId = GetUserId(reqTransfer.UserId);

        return FireRequest((api, requestId) => api.ReqFromBankToFutureByFuture(reqTransfer.GetMapField(), requestId));
    }
}