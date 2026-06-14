using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;
internal class OrderInsertProcessor(ClientContext context) : Processor(context, "报单")
{
    public void OnErrRtnOrderInsert(CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var input = new InputOrderField(_context.ClientSetting.TradeVersion, inputOrder);

        _context.LogInformation("私有流报单错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],InstrumentId[{InstrumentId}],Direction[{Direction}],CombOffsetFlag[{CombOffsetFlag}]",
                         rspInfoField.ErrorMsg, rspInfoField.ErrorId,
                         input.InstrumentId, input.Direction, input.GetFirstOffsetFlag());

        _context.HandleCallBack(input, rspInfoField);
    }

    public void OnRspOrderInsert(CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var input = new InputOrderField(_context.ClientSetting.TradeVersion, inputOrder);

        _context.LogInformation("报单错误:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],RequestID[{RequestId}],IsLast[{IsLast}],InstrumentId[{InstrumentId}],Direction[{Direction}],CombOffsetFlag[{CombOffsetFlag}]",
                         rspInfoField.ErrorMsg, rspInfoField.ErrorId, requestId, isLast,
                         input.InstrumentId, input.Direction, input.GetFirstOffsetFlag());

        _context.HandleCallBack(input, rspInfoField);
    }

    public void OnRtnOrder(CThostFtdcOrderField order)
    {
        var orderInfo = new OrderField(_context.ClientSetting.TradeVersion, order);

        _context.LogInformation("报单回报：{InstrumentId},{Direction},{CombOffsetFlag},{OrderStatus},价格{LimitPrice},手数{VolumeTotalOriginal},成交数{VolumeTraded},剩余数{VolumeTotal}",
            orderInfo.InstrumentId, orderInfo.Direction, orderInfo.GetFirstOffsetFlag(), orderInfo.OrderStatus, orderInfo.LimitPrice, orderInfo.VolumeTotalOriginal, orderInfo.VolumeTraded, orderInfo.VolumeTotal);

        _context.HandleCallBack(orderInfo);
    }

    public void OnRtnTrade(CThostFtdcTradeField trade)
    {
        var tradeField = new TradeField(_context.ClientSetting.TradeVersion, trade);

        _context.LogInformation("成交回报：{InstrumentId},{Direction},{CombOffsetFlag},价格{LimitPrice},手数{VolumeTotalOriginal}",
            tradeField.InstrumentId, tradeField.Direction, tradeField.OffsetFlag, tradeField.Price, tradeField.Volume);

        _context.HandleCallBack(tradeField);
    }

    public int ReqOrderInsert(InputOrderField inputOrder)
    {
        inputOrder.BrokerId = GetBrokerId(inputOrder.BrokerId);
        inputOrder.InvestorId = GetUserId(inputOrder.InvestorId);

        _context.LogInformation("请求报单：{InstrumentId},{Direction},{CombOffsetFlag},价格{LimitPrice},手数{VolumeTotalOriginal}",
                    inputOrder.InstrumentId, inputOrder.Direction, inputOrder.GetFirstOffsetFlag(), inputOrder.LimitPrice, inputOrder.VolumeTotalOriginal);

        return FireRequest((api, requestId) => api.ReqOrderInsert(inputOrder.GetMapField(), requestId));
    }
}
