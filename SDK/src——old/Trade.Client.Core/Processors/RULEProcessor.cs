using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.RULE;

namespace Trade.Client.Core.Processors;
internal class RULEProcessor(ClientContext context)
{
    private readonly QryRULEInstrParameterProcessor _qryRULEInstrParameterProcessor = new(context);
    private readonly QryRULEIntraParameterProcessor _qryRULEIntraParameterProcessor = new(context);
    private readonly QryRULEInterParameterProcessor _qryRULEInterParameterProcessor = new(context);
    private readonly QryInvestorProdRULEMarginProcessor _qryInvestorProdRULEMarginProcessor = new(context);

    public int ReqQryRULEInstrParameter(QryRULEInstrParameterField qryRULEInstrParameter)
    {
        return _qryRULEInstrParameterProcessor.ReqQryRULEInstrParameter(qryRULEInstrParameter);
    }

    public void OnRspQryRULEInstrParameter(CThostFtdcRULEInstrParameterField ruleInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRULEInstrParameterProcessor.OnRspQryRULEInstrParameter(ruleInstrParameter, rspInfo, requestId, isLast);
    }

    public int ReqQryRULEIntraParameter(QryRULEIntraParameterField qryRULEIntraParameter)
    {
        return _qryRULEIntraParameterProcessor.ReqQryRULEIntraParameter(qryRULEIntraParameter);
    }

    public void OnRspQryRULEIntraParameter(CThostFtdcRULEIntraParameterField ruleIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRULEIntraParameterProcessor.OnRspQryRULEIntraParameter(ruleIntraParameter, rspInfo, requestId, isLast);
    }

    public int ReqQryRULEInterParameter(QryRULEInterParameterField qryRULEInterParameter)
    {
        return _qryRULEInterParameterProcessor.ReqQryRULEInterParameter(qryRULEInterParameter);
    }

    public void OnRspQryRULEInterParameter(CThostFtdcRULEInterParameterField ruleInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRULEInterParameterProcessor.OnRspQryRULEInterParameter(ruleInterParameter, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorProdRULEMargin(QryInvestorProdRULEMarginField qryInvestorProdRULEMargin)
    {
        return _qryInvestorProdRULEMarginProcessor.ReqQryInvestorProdRULEMargin(qryInvestorProdRULEMargin);
    }

    public void OnRspQryInvestorProdRULEMargin(CThostFtdcInvestorProdRULEMarginField investorProdRULEMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorProdRULEMarginProcessor.OnRspQryInvestorProdRULEMargin(investorProdRULEMargin, rspInfo, requestId, isLast);
    }
}
