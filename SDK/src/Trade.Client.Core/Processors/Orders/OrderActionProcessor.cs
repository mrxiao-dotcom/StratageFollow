using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;

internal class OrderActionProcessor(ClientContext context)
    : OnRspProcessor<InputOrderActionField>(context, "报单操作", VersionType.Multiple)
{
    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="inputOrderAction">输入报单操作</param>
    /// <returns>请求编号</returns>
    public int ReqOrderAction(InputOrderActionField inputOrderAction)
    {
        inputOrderAction.BrokerId = GetBrokerId(inputOrderAction.BrokerId);
        inputOrderAction.InvestorId = GetUserId(inputOrderAction.InvestorId);

        return FireRequest((api, requestId) => api.ReqOrderAction(inputOrderAction.GetMapField(), requestId));
    }

    /// <summary>
    /// 报单操作请求响应
    /// </summary>
    /// <param name="inputOrderAction">输入报单操作</param>
    /// <param name="rspInfo">响应信息</param>
    /// <param name="requestId">请求编号</param>
    /// <param name="isLast">是否最后一条记录</param>
    public void OnRspOrderAction(CThostFtdcInputOrderActionField inputOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputOrderAction, rspInfo, requestId, isLast);
    }

    /// <summary>
    /// 报单操作错误回报
    /// </summary>
    /// <param name="orderAction">报单操作</param>
    /// <param name="rspInfo">响应信息</param>
    public void OnErrRtnOrderAction(CThostFtdcOrderActionField orderAction, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("私有流报单操作错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
                          rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }
}