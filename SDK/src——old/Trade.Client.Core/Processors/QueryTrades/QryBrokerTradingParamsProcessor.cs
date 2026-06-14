using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

/// <summary>
/// 查询经纪公司交易参数处理器
/// </summary>
internal class QryBrokerTradingParamsProcessor(ClientContext context)
    : OnRspProcessor<BrokerTradingParamsField>(context, "查询经纪公司交易参数")
{
    /// <summary>
    /// 查询经纪公司交易参数
    /// </summary>
    /// <param name="qryBrokerTradingParams">查询经纪公司交易参数字段信息</param>
    /// <returns>请求编号</returns>
    public int ReqQryBrokerTradingParams(QryBrokerTradingParamsField qryBrokerTradingParams)
    {
        qryBrokerTradingParams.BrokerId = GetBrokerId(qryBrokerTradingParams.BrokerId);
        qryBrokerTradingParams.InvestorId = GetUserId(qryBrokerTradingParams.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryBrokerTradingParams(qryBrokerTradingParams.GetMapField(), requestId));
    }

    /// <summary>
    /// 查询经纪公司交易参数响应
    /// </summary>
    /// <param name="brokerTradingParams">经纪公司交易参数</param>
    /// <param name="rspInfo">响应信息</param>
    /// <param name="requestId">请求编号</param>
    /// <param name="isLast">是否最后一条记录</param>
    public void OnRspQryBrokerTradingParams(CThostFtdcBrokerTradingParamsField brokerTradingParams, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(brokerTradingParams, rspInfo, requestId, isLast);
    }
}