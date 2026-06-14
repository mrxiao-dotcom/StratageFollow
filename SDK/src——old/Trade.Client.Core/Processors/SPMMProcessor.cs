using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.SPMM;

namespace Trade.Client.Core.Processors;
internal class SPMMProcessor(ClientContext context)
{
    private readonly QryInvestorCommoditySPMMMarginProcessor _qryInvestorCommoditySPMMMarginProcessor = new(context);
    private readonly QryInvestorCommodityGroupSPMMMarginProcessor _qryInvestorCommodityGroupSPMMMarginProcessor = new(context);
    private readonly QrySPMMInstParamProcessor _qrySPMMInstParamProcessor = new(context);
    private readonly QrySPMMProductParamProcessor _qrySPMMProductParamProcessor = new(context);

    public int ReqQryInvestorCommoditySPMMMargin(QryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin)
    {
        return _qryInvestorCommoditySPMMMarginProcessor.ReqQryInvestorCommoditySPMMMargin(qryInvestorCommoditySPMMMargin);
    }

    public void OnRspQryInvestorCommoditySPMMMargin(CThostFtdcInvestorCommoditySPMMMarginField investorCommoditySPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorCommoditySPMMMarginProcessor.OnRspQryInvestorCommoditySPMMMargin(investorCommoditySPMMMargin, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorCommodityGroupSPMMMargin(QryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin)
    {
        return _qryInvestorCommodityGroupSPMMMarginProcessor.ReqQryInvestorCommodityGroupSPMMMargin(qryInvestorCommodityGroupSPMMMargin);
    }

    public void OnRspQryInvestorCommodityGroupSPMMMargin(CThostFtdcInvestorCommodityGroupSPMMMarginField investorCommodityGroupSPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorCommodityGroupSPMMMarginProcessor.OnRspQryInvestorCommodityGroupSPMMMargin(investorCommodityGroupSPMMMargin, rspInfo, requestId, isLast);
    }

    public int ReqQrySPMMInstParam(QrySPMMInstParamField qrySPMMInstParam)
    {
        return _qrySPMMInstParamProcessor.ReqQrySPMMInstParam(qrySPMMInstParam);
    }

    public void OnRspQrySPMMInstParam(CThostFtdcSPMMInstParamField spmmInstParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPMMInstParamProcessor.OnRspQrySPMMInstParam(spmmInstParam, rspInfo, requestId, isLast);
    }

    public int ReqQrySPMMProductParam(QrySPMMProductParamField qrySPMMProductParam)
    {
        return _qrySPMMProductParamProcessor.ReqQrySPMMProductParam(qrySPMMProductParam);
    }

    public void OnRspQrySPMMProductParam(CThostFtdcSPMMProductParamField spmmProductParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPMMProductParamProcessor.OnRspQrySPMMProductParam(spmmProductParam, rspInfo, requestId, isLast);
    }
}
