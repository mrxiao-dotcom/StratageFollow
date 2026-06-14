using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryDepthMarketDataProcessor(ClientContext context)
    : OnRspQryListResultProcessor<DepthMarketDataField>(context, "查询行情深度数据", VersionType.Multiple)
{
    public int ReqQryDepthMarketData(QryDepthMarketDataField qryDepthMarketData)
    {
        return FireQryRequest((api, requestId) => api.ReqQryDepthMarketData(qryDepthMarketData.GetMapField(), requestId));
    }

    public void OnRspQryDepthMarketData(CThostFtdcDepthMarketDataField depthMarketData, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(depthMarketData, rspInfo, requestId, isLast);
    }
}