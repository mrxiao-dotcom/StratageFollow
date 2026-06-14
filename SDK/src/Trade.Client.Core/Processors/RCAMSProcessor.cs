using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.RCAMS;

namespace Trade.Client.Core.Processors;
internal class RCAMSProcessor(ClientContext context)
{
    private readonly QryRCAMSCombProductInfoProcessor _qryRCAMSCombProductInfoProcessor = new(context);
    private readonly QryRCAMSInstrParameterProcessor _qryRCAMSInstrParameterProcessor = new(context);
    private readonly QryRCAMSIntraParameterProcessor _qryRCAMSIntraParameterProcessor = new(context);
    private readonly QryRCAMSInterParameterProcessor _qryRCAMSInterParameterProcessor = new(context);
    private readonly QryRCAMSShortOptAdjustParamProcessor _qryRCAMSShortOptAdjustParamProcessor = new(context);
    private readonly QryInvestorProdRCAMSMarginProcessor _qryInvestorProdRCAMSMarginProcessor = new(context);
    private readonly QryRCAMSInvestorCombPositionProcessor _qryRCAMSInvestorCombPositionProcessor = new(context);

    public int ReqQryRCAMSCombProductInfo(QryRCAMSCombProductInfoField qryRCAMSCombProductInfo)
    {
        return _qryRCAMSCombProductInfoProcessor.ReqQryRCAMSCombProductInfo(qryRCAMSCombProductInfo);
    }

    public void OnRspQryRCAMSCombProductInfo(CThostFtdcRCAMSCombProductInfoField rcamsCombProductInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRCAMSCombProductInfoProcessor.OnRspQryRCAMSCombProductInfo(rcamsCombProductInfo, rspInfo, requestId, isLast);
    }

    public int ReqQryRCAMSInstrParameter(QryRCAMSInstrParameterField qryRCAMSInstrParameter)
    {
        return _qryRCAMSInstrParameterProcessor.ReqQryRCAMSInstrParameter(qryRCAMSInstrParameter);
    }

    public void OnRspQryRCAMSInstrParameter(CThostFtdcRCAMSInstrParameterField rcamsInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRCAMSInstrParameterProcessor.OnRspQryRCAMSInstrParameter(rcamsInstrParameter, rspInfo, requestId, isLast);
    }

    public int ReqQryRCAMSIntraParameter(QryRCAMSIntraParameterField qryRCAMSIntraParameter)
    {
        return _qryRCAMSIntraParameterProcessor.ReqQryRCAMSIntraParameter(qryRCAMSIntraParameter);
    }

    public void OnRspQryRCAMSIntraParameter(CThostFtdcRCAMSIntraParameterField rcamsIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRCAMSIntraParameterProcessor.OnRspQryRCAMSIntraParameter(rcamsIntraParameter, rspInfo, requestId, isLast);
    }

    public int ReqQryRCAMSInterParameter(QryRCAMSInterParameterField qryRCAMSInterParameter)
    {
        return _qryRCAMSInterParameterProcessor.ReqQryRCAMSInterParameter(qryRCAMSInterParameter);
    }

    public void OnRspQryRCAMSInterParameter(CThostFtdcRCAMSInterParameterField rcamsInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRCAMSInterParameterProcessor.OnRspQryRCAMSInterParameter(rcamsInterParameter, rspInfo, requestId, isLast);
    }

    public int ReqQryRCAMSShortOptAdjustParam(QryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam)
    {
        return _qryRCAMSShortOptAdjustParamProcessor.ReqQryRCAMSShortOptAdjustParam(qryRCAMSShortOptAdjustParam);
    }

    public void OnRspQryRCAMSShortOptAdjustParam(CThostFtdcRCAMSShortOptAdjustParamField rcamsShortOptAdjustParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRCAMSShortOptAdjustParamProcessor.OnRspQryRCAMSShortOptAdjustParam(rcamsShortOptAdjustParam, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorProdRCAMSMargin(QryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin)
    {
        return _qryInvestorProdRCAMSMarginProcessor.ReqQryInvestorProdRCAMSMargin(qryInvestorProdRCAMSMargin);
    }

    public void OnRspQryInvestorProdRCAMSMargin(CThostFtdcInvestorProdRCAMSMarginField investorProdRCAMSMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorProdRCAMSMarginProcessor.OnRspQryInvestorProdRCAMSMargin(investorProdRCAMSMargin, rspInfo, requestId, isLast);
    }

    public int ReqQryRCAMSInvestorCombPosition(QryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition)
    {
        return _qryRCAMSInvestorCombPositionProcessor.ReqQryRCAMSInvestorCombPosition(qryRCAMSInvestorCombPosition);
    }

    public void OnRspQryRCAMSInvestorCombPosition(CThostFtdcRCAMSInvestorCombPositionField rcamsInvestorCombPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRCAMSInvestorCombPositionProcessor.OnRspQryRCAMSInvestorCombPosition(rcamsInvestorCombPosition, rspInfo, requestId, isLast);
    }
}
