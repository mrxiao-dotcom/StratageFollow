using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ExecOrders;

internal class ExecOrderInsertProcessor(ClientContext context)
    : OnRspProcessor<InputExecOrderField>(context, "执行宣告录入", VersionType.Multiple)
{
    public void OnRtnExecOrder(CThostFtdcExecOrderField execOrder)
    {
        var execOrderField = new ExecOrderField(_context.ClientSetting.TradeVersion, execOrder);

        _context.LogInformation("执行宣告通知：{InstrumentId},{Volume},{ActionType},{OffsetFlag},{HedgeFlag}",
             execOrderField.InstrumentId, execOrderField.Volume, execOrderField.ActionType, execOrderField.OffsetFlag, execOrderField.HedgeFlag);
    }

    public void OnErrRtnExecOrderInsert(CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo)
    {
        var inputExecOrderField = new InputExecOrderField(_context.ClientSetting.TradeVersion, inputExecOrder);

        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("执行宣告录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],InstrumentId[{InstrumentId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId, inputExecOrderField.InstrumentId);
    }

    public void OnRspExecOrderInsert(CThostFtdcInputExecOrderField execOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(execOrder, rspInfo, requestId, isLast);
    }

    public int ReqExecOrderInsert(InputExecOrderField execOrder)
    {
        execOrder.BrokerId = GetBrokerId(execOrder.BrokerId);
        execOrder.InvestorId = GetUserId(execOrder.InvestorId);

        return FireRequest((api, requestId) => api.ReqExecOrderInsert(execOrder.GetMapField(), requestId));
    }
}