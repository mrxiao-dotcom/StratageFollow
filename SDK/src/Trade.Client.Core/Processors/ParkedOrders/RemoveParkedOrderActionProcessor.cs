using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ParkedOrders;

/// <summary>
/// 预埋撤单删除处理器
/// </summary>
internal class RemoveParkedOrderActionProcessor(ClientContext context)
    : OnRspProcessor<RemoveParkedOrderActionField>(context, "预埋撤单删除")
{
    /// <summary>
    /// 删除预埋撤单
    /// </summary>
    /// <param name="removeParkedOrderAction">删除预埋撤单字段信息</param>
    /// <returns>请求ID</returns>
    public int ReqRemoveParkedOrderAction(RemoveParkedOrderActionField removeParkedOrderAction)
    {
        removeParkedOrderAction.BrokerId = GetBrokerId(removeParkedOrderAction.BrokerId);
        removeParkedOrderAction.InvestorId = GetUserId(removeParkedOrderAction.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqRemoveParkedOrderAction(removeParkedOrderAction.GetMapField(), requestId));
    }

    /// <summary>
    /// 删除预埋撤单响应
    /// </summary>
    /// <param name="removeParkedOrderAction">删除预埋撤单字段信息</param>
    /// <param name="rspInfo">响应信息</param>
    /// <param name="requestId">请求ID</param>
    /// <param name="isLast">是否最后一条记录</param>
    public void OnRspRemoveParkedOrderAction(CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(removeParkedOrderAction, rspInfo, requestId, isLast);
    }
}