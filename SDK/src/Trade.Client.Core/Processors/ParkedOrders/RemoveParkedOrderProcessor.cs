using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ParkedOrders;

/// <summary>
/// 预埋单删除处理器
/// </summary>
internal class RemoveParkedOrderProcessor(ClientContext context)
    : OnRspProcessor<RemoveParkedOrderField>(context, "预埋单删除")
{
    /// <summary>
    /// 删除预埋单
    /// </summary>
    /// <param name="removeParkedOrder">删除预埋单字段信息</param>
    /// <returns>请求ID</returns>
    public int ReqRemoveParkedOrder(RemoveParkedOrderField removeParkedOrder)
    {
        removeParkedOrder.BrokerId = GetBrokerId(removeParkedOrder.BrokerId);
        removeParkedOrder.InvestorId = GetUserId(removeParkedOrder.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqRemoveParkedOrder(removeParkedOrder.GetMapField(), requestId));
    }

    /// <summary>
    /// 删除预埋单响应
    /// </summary>
    /// <param name="removeParkedOrder">删除预埋单字段信息</param>
    /// <param name="rspInfo">响应信息</param>
    /// <param name="requestId">请求ID</param>
    /// <param name="isLast">是否最后一条记录</param>
    public void OnRspRemoveParkedOrder(CThostFtdcRemoveParkedOrderField removeParkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(removeParkedOrder, rspInfo, requestId, isLast);
    }
}