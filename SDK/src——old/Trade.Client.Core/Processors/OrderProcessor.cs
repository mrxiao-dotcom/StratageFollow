using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Orders;

namespace Trade.Client.Core.Processors;
internal class OrderProcessor(ClientContext context)
{
    private readonly QryOrderProcessor _qryOrderProcessor = new(context);
    private readonly QryTradeProcessor _qryTradeProcessor = new(context);
    private readonly QryInvestorPositionProcessor _qryInvestorPositionProcessor = new(context);
    private readonly QryInvestorPositionDetailProcessor _qryInvestorPositionDetailProcessor = new(context);
    private readonly OrderInsertProcessor _orderInsertProcessor = new(context);
    private readonly OrderActionProcessor _orderActionProcessor = new(context);
    private readonly BatchOrderActionProcessor _batchOrderActionProcessor = new(context);

    #region 查询相关
    public int ReqQryOrder(QryOrderField qryOrder)
    {
        return _qryOrderProcessor.ReqQryOrder(qryOrder);
    }

    public void OnRspQryOrder(CThostFtdcOrderField order, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryOrderProcessor.OnRspQryOrder(order, rspInfo, requestId, isLast);
    }

    public int ReqQryTrade(QryTradeField qryTrade)
    {
        return _qryTradeProcessor.ReqQryTrade(qryTrade);
    }

    public void OnRspQryTrade(CThostFtdcTradeField trade, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryTradeProcessor.OnRspQryTrade(trade, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorPosition(QryInvestorPositionField qryInvestorPosition)
    {
        return _qryInvestorPositionProcessor.ReqQryInvestorPosition(qryInvestorPosition);
    }

    public void OnRspQryInvestorPosition(CThostFtdcInvestorPositionField investorPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorPositionProcessor.OnRspQryInvestorPosition(investorPosition, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorPositionDetail(QryInvestorPositionDetailField qryInvestorPositionDetail)
    {
        return _qryInvestorPositionDetailProcessor.ReqQryInvestorPositionDetail(qryInvestorPositionDetail);
    }

    public void OnRspQryInvestorPositionDetail(CThostFtdcInvestorPositionDetailField investorPositionDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorPositionDetailProcessor.OnRspQryInvestorPositionDetail(investorPositionDetail, rspInfo, requestId, isLast);
    }
    #endregion

    #region 报单相关

    public int ReqOrderInsert(InputOrderField inputOrder)
    {
        return _orderInsertProcessor.ReqOrderInsert(inputOrder);
    }

    public void OnErrRtnOrderInsert(CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo)
    {
        _orderInsertProcessor.OnErrRtnOrderInsert(inputOrder, rspInfo);
    }

    public void OnRspOrderInsert(CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderInsertProcessor.OnRspOrderInsert(inputOrder, rspInfo, requestId, isLast);
    }

    public void OnRtnOrder(CThostFtdcOrderField order)
    {
        _orderInsertProcessor.OnRtnOrder(order);
    }

    public void OnRtnTrade(CThostFtdcTradeField trade)
    {
        _orderInsertProcessor.OnRtnTrade(trade);
    }
    #endregion

    #region 委托操作
    public int ReqOrderAction(InputOrderActionField inputOrderAction)
    {
        return _orderActionProcessor.ReqOrderAction(inputOrderAction);
    }

    public void OnErrRtnOrderAction(CThostFtdcOrderActionField orderAction, CThostFtdcRspInfoField rspInfo)
    {
        _orderActionProcessor.OnErrRtnOrderAction(orderAction, rspInfo);
    }

    public void OnRspOrderAction(CThostFtdcInputOrderActionField inputOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderActionProcessor.OnRspOrderAction(inputOrderAction, rspInfo, requestId, isLast);
    }

    public void OnRspBatchOrderAction(CThostFtdcInputBatchOrderActionField inputBatchOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _batchOrderActionProcessor.OnRspBatchOrderAction(inputBatchOrderAction, rspInfo, requestId, isLast);
    }

    public void OnErrRtnBatchOrderAction(CThostFtdcBatchOrderActionField batchOrderAction, CThostFtdcRspInfoField rspInfo)
    {
        _batchOrderActionProcessor.OnErrRtnBatchOrderAction(batchOrderAction, rspInfo);
    }

    public int ReqBatchOrderAction(InputBatchOrderActionField inputBatchOrderAction)
    {
        return _batchOrderActionProcessor.ReqBatchOrderAction(inputBatchOrderAction);
    }
    #endregion

    #region 条件单相关
    public void OnRtnErrorConditionalOrder(CThostFtdcErrorConditionalOrderField errorConditionalOrder)
    {
        context.LogInformation("查询错误报单操作通知：{InstrumentId},{OrderRef},{ErrorMsg}",
             errorConditionalOrder.InstrumentId, errorConditionalOrder.OrderRef, errorConditionalOrder.ErrorMsg);
    }
    #endregion
}
