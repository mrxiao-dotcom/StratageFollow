using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Cfmmcts;
internal class QryCFMMCTradingAccountTokenProcessor(ClientContext context)
 : OnRspProcessor<QueryCFMMCTradingAccountTokenField>(context, "查询监控中心用户令牌")
{
    public void OnRtnCFMMCTradingAccountToken(CThostFtdcCFMMCTradingAccountTokenField cFMMCTradingAccountToken)
    {
        _context.LogInformation("保证金监控中心用户令牌通知：{Token}",
             cFMMCTradingAccountToken.Token);
    }

    public void OnRspQueryCFMMCTradingAccountToken(CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(queryCFMMCTradingAccountToken, rspInfo, requestId, isLast);
    }

    public int ReqQueryCFMMCTradingAccountToken(QueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken)
    {
        queryCFMMCTradingAccountToken.BrokerId = GetBrokerId(queryCFMMCTradingAccountToken.BrokerId);
        queryCFMMCTradingAccountToken.InvestorId = GetUserId(queryCFMMCTradingAccountToken.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken.GetMapField(), requestId));
    }
}