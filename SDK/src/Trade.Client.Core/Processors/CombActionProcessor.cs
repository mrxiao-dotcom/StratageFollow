using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.CombActions;

namespace Trade.Client.Core.Processors;

internal class CombActionProcessor(ClientContext context)
{
    private readonly QryInvestorPositionCombineDetailProcessor _qryInvestorPositionCombineDetailProcessor = new(context);
    private readonly QryCombPromotionParamProcessor _qryCombPromotionParamProcessor = new(context);
    private readonly QryCombActionProcessor _qryCombActionProcessor = new(context);
    private readonly CombActionInsertProcessor _combActionInsertProcessor = new(context);

    public int ReqQryInvestorPositionCombineDetail(QryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail)
    {
        return _qryInvestorPositionCombineDetailProcessor.ReqQryInvestorPositionCombineDetail(qryInvestorPositionCombineDetail);
    }

    public void OnRspQryInvestorPositionCombineDetail(CThostFtdcInvestorPositionCombineDetailField investorPositionCombineDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorPositionCombineDetailProcessor.OnRspQryInvestorPositionCombineDetail(investorPositionCombineDetail, rspInfo, requestId, isLast);
    }

    public int ReqQryCombPromotionParam(QryCombPromotionParamField qryCombPromotionParam)
    {
        return _qryCombPromotionParamProcessor.ReqQryCombPromotionParam(qryCombPromotionParam);
    }

    public void OnRspQryCombPromotionParam(CThostFtdcCombPromotionParamField combPromotionParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryCombPromotionParamProcessor.OnRspQryCombPromotionParam(combPromotionParam, rspInfo, requestId, isLast);
    }

    public int ReqCombActionInsert(InputCombActionField inputCombAction)
    {
        return _combActionInsertProcessor.ReqCombActionInsert(inputCombAction);
    }

    public void OnRspCombActionInsert(CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _combActionInsertProcessor.OnRspCombActionInsert(inputCombAction, rspInfo, requestId, isLast);
    }

    public void OnRtnCombAction(CThostFtdcCombActionField combAction)
    {
        _combActionInsertProcessor.OnRtnCombAction(combAction);
    }

    public void OnErrRtnCombActionInsert(CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo)
    {
        _combActionInsertProcessor.OnErrRtnCombActionInsert(inputCombAction, rspInfo);
    }

    public int ReqQryCombAction(QryCombActionField qryCombAction)
    {
        return _qryCombActionProcessor.ReqQryCombAction(qryCombAction);
    }

    public void OnRspQryCombAction(CThostFtdcCombActionField combAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryCombActionProcessor.OnRspQryCombAction(combAction, rspInfo, requestId, isLast);
    }
}