using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.ExecOrders;

namespace Trade.Client.Core.Processors;

internal class ExecOrderProcessor(ClientContext context)
{
    private readonly ExecOrderInsertProcessor _execOrderInsertProcessor = new(context);
    private readonly ExecOrderActionProcessor _execOrderActionProcessor = new(context);
    private readonly QryExecOrderProcessor _qryExecOrderProcessor = new(context);

    public void OnRspExecOrderInsert(CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _execOrderInsertProcessor.OnRspExecOrderInsert(inputExecOrder, rspInfo, requestId, isLast);
    }

    public void OnRspExecOrderAction(CThostFtdcInputExecOrderActionField inputExecOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _execOrderActionProcessor.OnRspExecOrderAction(inputExecOrderAction, rspInfo, requestId, isLast);
    }

    public void OnRtnExecOrder(CThostFtdcExecOrderField execOrder)
    {
        _execOrderInsertProcessor.OnRtnExecOrder(execOrder);
    }

    public void OnErrRtnExecOrderInsert(CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo)
    {
        _execOrderInsertProcessor.OnErrRtnExecOrderInsert(inputExecOrder, rspInfo);
    }

    public void OnErrRtnExecOrderAction(CThostFtdcExecOrderActionField execOrderAction, CThostFtdcRspInfoField rspInfo)
    {
        _execOrderActionProcessor.OnErrRtnExecOrderAction(execOrderAction, rspInfo);
    }

    public void OnRspQryExecOrder(CThostFtdcExecOrderField execOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryExecOrderProcessor.OnRspQryExecOrder(execOrder, rspInfo, requestId, isLast);
    }

    public int ReqQryExecOrder(QryExecOrderField qryExecOrder)
    {
        return _qryExecOrderProcessor.ReqQryExecOrder(qryExecOrder);
    }

    public int ReqExecOrderInsert(InputExecOrderField execOrder)
    {
        return _execOrderInsertProcessor.ReqExecOrderInsert(execOrder);
    }

    public int ReqExecOrderAction(InputExecOrderActionField execOrderAction)
    {
        return _execOrderActionProcessor.ReqExecOrderAction(execOrderAction);
    }
}