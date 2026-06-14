using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.ParkedOrders;

namespace Trade.Client.Core.Processors;

internal class ParkedOrderProcessor(ClientContext context)
{
    private readonly QryParkedOrderProcessor _qryParkedOrderProcessor = new(context);
    private readonly QryParkedOrderActionProcessor _qryParkedOrderActionProcessor = new(context);
    private readonly ParkedOrderInsertProcessor _parkedOrderInsertProcessor = new(context);
    private readonly ParkedOrderActionProcessor _parkedOrderActionProcessor = new(context);
    private readonly RemoveParkedOrderProcessor _removeParkedOrderProcessor = new(context);
    private readonly RemoveParkedOrderActionProcessor _removeParkedOrderActionProcessor = new(context);

    public int ReqQryParkedOrder(QryParkedOrderField qryParkedOrder)
    {
        return _qryParkedOrderProcessor.ReqQryParkedOrder(qryParkedOrder);
    }

    public void OnRspQryParkedOrder(CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryParkedOrderProcessor.OnRspQryParkedOrder(parkedOrder, rspInfo, requestId, isLast);
    }

    public int ReqQryParkedOrderAction(QryParkedOrderActionField qryParkedOrderAction)
    {
        return _qryParkedOrderActionProcessor.ReqQryParkedOrderAction(qryParkedOrderAction);
    }

    public void OnRspQryParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryParkedOrderActionProcessor.OnRspQryParkedOrderAction(parkedOrderAction, rspInfo, requestId, isLast);
    }

    public int ReqParkedOrderInsert(ParkedOrderField parkedOrder)
    {
        return _parkedOrderInsertProcessor.ReqParkedOrderInsert(parkedOrder);
    }

    public void OnRspParkedOrderInsert(CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderInsertProcessor.OnRspParkedOrderInsert(parkedOrder, rspInfo, requestId, isLast);
    }

    public int ReqParkedOrderAction(ParkedOrderActionField parkedOrderAction)
    {
        return _parkedOrderActionProcessor.ReqParkedOrderAction(parkedOrderAction);
    }

    public void OnRspParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderActionProcessor.OnRspParkedOrderAction(parkedOrderAction, rspInfo, requestId, isLast);
    }

    public int ReqRemoveParkedOrder(RemoveParkedOrderField removeParkedOrder)
    {
        return _removeParkedOrderProcessor.ReqRemoveParkedOrder(removeParkedOrder);
    }

    public void OnRspRemoveParkedOrder(CThostFtdcRemoveParkedOrderField removeParkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _removeParkedOrderProcessor.OnRspRemoveParkedOrder(removeParkedOrder, rspInfo, requestId, isLast);
    }

    public int ReqRemoveParkedOrderAction(RemoveParkedOrderActionField removeParkedOrderAction)
    {
        return _removeParkedOrderActionProcessor.ReqRemoveParkedOrderAction(removeParkedOrderAction);
    }

    public void OnRspRemoveParkedOrderAction(CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _removeParkedOrderActionProcessor.OnRspRemoveParkedOrderAction(removeParkedOrderAction, rspInfo, requestId, isLast);
    }
}