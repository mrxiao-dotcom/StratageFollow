using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

/// <summary>
/// 查询经纪公司交易算法处理器
/// </summary>
internal class QryBrokerTradingAlgosProcessor(ClientContext context)
    : OnRspQryListResultProcessor<BrokerTradingAlgosField>(context, "查询经纪公司交易算法", VersionType.Multiple)
{
    /// <summary>
    /// 查询经纪公司交易算法
    /// </summary>
    /// <param name="qryBrokerTradingAlgos">查询经纪公司交易算法字段信息</param>
    /// <returns>请求编号</returns>
    public int ReqQryBrokerTradingAlgos(QryBrokerTradingAlgosField qryBrokerTradingAlgos)
    {
        qryBrokerTradingAlgos.BrokerId = GetBrokerId(qryBrokerTradingAlgos.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQryBrokerTradingAlgos(qryBrokerTradingAlgos.GetMapField(), requestId));
    }

    /// <summary>
    /// 查询经纪公司交易算法响应
    /// </summary>
    /// <param name="brokerTradingAlgos">经纪公司交易算法</param>
    /// <param name="rspInfo">响应信息</param>
    /// <param name="requestId">请求编号</param>
    /// <param name="isLast">是否最后一条记录</param>
    public void OnRspQryBrokerTradingAlgos(CThostFtdcBrokerTradingAlgosField brokerTradingAlgos, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(brokerTradingAlgos, rspInfo, requestId, isLast);
    }
}