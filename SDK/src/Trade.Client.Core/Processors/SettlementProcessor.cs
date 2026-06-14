using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.SettlementInfos;

namespace Trade.Client.Core.Processors;

internal class SettlementProcessor(ClientContext context)
{
    private readonly QrySettlementInfoProcessor _qrySettlementInfoProcessor = new(context);
    private readonly QrySettlementInfoConfirmProcessor _qrySettlementInfoConfirmProcessor = new(context);
    private readonly SettlementInfoConfirmProcessor _settlementInfoConfirmProcessor = new(context);

    public int ReqSettlementInfoConfirm(SettlementInfoConfirmField pSettlementInfoConfirm)
    {
        return _settlementInfoConfirmProcessor.ReqSettlementInfoConfirm(pSettlementInfoConfirm);
    }

    public void OnRspSettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _settlementInfoConfirmProcessor.OnRspSettlementInfoConfirm(settlementInfoConfirm, rspInfo, requestId, isLast);
    }

    public int ReqQrySettlementInfoConfirm(QrySettlementInfoConfirmField qrySettlementInfoConfirm)
    {
        return _qrySettlementInfoConfirmProcessor.ReqQrySettlementInfoConfirm(qrySettlementInfoConfirm);
    }

    public void OnRspQrySettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySettlementInfoConfirmProcessor.OnRspQrySettlementInfoConfirm(settlementInfoConfirm, rspInfo, requestId, isLast);
    }

    public int ReqQrySettlementInfo(QrySettlementInfoField qrySettlementInfo)
    {
        return _qrySettlementInfoProcessor.ReqQrySettlementInfo(qrySettlementInfo);
    }

    public void OnRspQrySettlementInfo(CThostFtdcSettlementInfoField settlementInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySettlementInfoProcessor.OnRspQrySettlementInfo(settlementInfo, rspInfo, requestId, isLast);
    }
}