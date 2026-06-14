using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryTradingCodeProcessor(ClientContext context)
    : OnRspQryListResultProcessor<TradingCodeField>(context, "查询交易编码")
{
    public int ReqQryTradingCode(QryTradingCodeField qryTradingCode)
    {
        qryTradingCode.BrokerId = GetBrokerId(qryTradingCode.BrokerId);
        qryTradingCode.InvestorId = GetUserId(qryTradingCode.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryTradingCode(qryTradingCode.GetMapField(), requestId));
    }

    public void OnRspQryTradingCode(CThostFtdcTradingCodeField tradingCode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(tradingCode, rspInfo, requestId, isLast);
    }
}
