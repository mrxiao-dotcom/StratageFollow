using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;

internal class BatchOrderActionProcessor(ClientContext context)
    : OnRspProcessor<InputBatchOrderActionField>(context, "批量报单操作", VersionType.Multiple)
{
    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="inputBatchOrderAction">输入批量报单操作</param>
    /// <returns>请求编号</returns>
    public int ReqBatchOrderAction(InputBatchOrderActionField inputBatchOrderAction)
    {
        inputBatchOrderAction.BrokerId = GetBrokerId(inputBatchOrderAction.BrokerId);
        inputBatchOrderAction.InvestorId = GetUserId(inputBatchOrderAction.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqBatchOrderAction(inputBatchOrderAction.GetMapField(), requestId));
    }

    /// <summary>
    /// 批量报单操作请求响应
    /// </summary>
    /// <param name="inputBatchOrderAction">输入批量报单操作</param>
    /// <param name="rspInfo">响应信息</param>
    /// <param name="requestId">请求编号</param>
    /// <param name="isLast">是否最后一条记录</param>
    public void OnRspBatchOrderAction(CThostFtdcInputBatchOrderActionField inputBatchOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputBatchOrderAction, rspInfo, requestId, isLast);
    }

    /// <summary>
    /// 批量报单操作错误回报
    /// </summary>
    /// <param name="batchOrderAction">批量报单操作</param>
    /// <param name="rspInfo">响应信息</param>
    public void OnErrRtnBatchOrderAction(CThostFtdcBatchOrderActionField batchOrderAction, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("私有流批量报单操作错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
                          rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }
}