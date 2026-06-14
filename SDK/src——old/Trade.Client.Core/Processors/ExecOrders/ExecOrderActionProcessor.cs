using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ExecOrders;

internal class ExecOrderActionProcessor(ClientContext context)
    : OnRspProcessor<InputExecOrderActionField>(context, "执行宣告操作")
{
    public void OnErrRtnExecOrderAction(CThostFtdcExecOrderActionField execOrderAction, CThostFtdcRspInfoField rspInfo)
    {
        var execOrderActionFiled = new ExecOrderActionField(_context.ClientSetting.TradeVersion, execOrderAction);

        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("执行宣告操作错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],InstrumentId[{InstrumentId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId, execOrderActionFiled.InstrumentId);
    }

    public void OnRspExecOrderAction(CThostFtdcInputExecOrderActionField execOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(execOrderAction, rspInfo, requestId, isLast);
    }

    public int ReqExecOrderAction(InputExecOrderActionField execOrderAction)
    {
        execOrderAction.BrokerId = GetBrokerId(execOrderAction.BrokerId);
        execOrderAction.InvestorId = GetUserId(execOrderAction.InvestorId);

        return FireRequest((api, requestId) => api.ReqExecOrderAction(execOrderAction.GetMapField(), requestId));
    }
}