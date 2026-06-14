using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.SPBM;

namespace Trade.Client.Core.Processors;

internal class SPBMProcessor(ClientContext context)
{
    private readonly QrySPBMFutureParameterProcessor _qrySPBMFutureParameterProcessor = new(context);
    private readonly QrySPBMOptionParameterProcessor _qrySPBMOptionParameterProcessor = new(context);
    private readonly QrySPBMIntraParameterProcessor _qrySPBMIntraParameterProcessor = new(context);
    private readonly QrySPBMInterParameterProcessor _qrySPBMInterParameterProcessor = new(context);
    private readonly QrySPBMPortfDefinitionProcessor _qrySPBMPortfDefinitionProcessor = new(context);
    private readonly QrySPBMInvestorPortfDefProcessor _qrySPBMInvestorPortfDefProcessor = new(context);
    private readonly QryInvestorProdSPBMDetailProcessor _qryInvestorProdSPBMDetailProcessor = new(context);
    private readonly QrySPBMAddOnInterParameterProcessor _qrySPBMAddOnInterParameterProcessor = new(context);

    public int ReqQrySPBMFutureParameter(QrySPBMFutureParameterField qrySPBMFutureParameter)
    {
        return _qrySPBMFutureParameterProcessor.ReqQrySPBMFutureParameter(qrySPBMFutureParameter);
    }

    public void OnRspQrySPBMFutureParameter(CThostFtdcSPBMFutureParameterField spbmFutureParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMFutureParameterProcessor.OnRspQrySPBMFutureParameter(spbmFutureParameter, rspInfo, requestId, isLast);
    }

    public int ReqQrySPBMOptionParameter(QrySPBMOptionParameterField qrySPBMOptionParameter)
    {
        return _qrySPBMOptionParameterProcessor.ReqQrySPBMOptionParameter(qrySPBMOptionParameter);
    }

    public void OnRspQrySPBMOptionParameter(CThostFtdcSPBMOptionParameterField spbmOptionParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMOptionParameterProcessor.OnRspQrySPBMOptionParameter(spbmOptionParameter, rspInfo, requestId, isLast);
    }

    public int ReqQrySPBMIntraParameter(QrySPBMIntraParameterField qrySPBMIntraParameter)
    {
        return _qrySPBMIntraParameterProcessor.ReqQrySPBMIntraParameter(qrySPBMIntraParameter);
    }

    public void OnRspQrySPBMIntraParameter(CThostFtdcSPBMIntraParameterField spbmIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMIntraParameterProcessor.OnRspQrySPBMIntraParameter(spbmIntraParameter, rspInfo, requestId, isLast);
    }

    public int ReqQrySPBMInterParameter(QrySPBMInterParameterField qrySPBMInterParameter)
    {
        return _qrySPBMInterParameterProcessor.ReqQrySPBMInterParameter(qrySPBMInterParameter);
    }

    public void OnRspQrySPBMInterParameter(CThostFtdcSPBMInterParameterField spbmInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMInterParameterProcessor.OnRspQrySPBMInterParameter(spbmInterParameter, rspInfo, requestId, isLast);
    }

    public int ReqQrySPBMPortfDefinition(QrySPBMPortfDefinitionField qrySPBMPortfDefinition)
    {
        return _qrySPBMPortfDefinitionProcessor.ReqQrySPBMPortfDefinition(qrySPBMPortfDefinition);
    }

    public void OnRspQrySPBMPortfDefinition(CThostFtdcSPBMPortfDefinitionField spbmPortfDefinition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMPortfDefinitionProcessor.OnRspQrySPBMPortfDefinition(spbmPortfDefinition, rspInfo, requestId, isLast);
    }

    public int ReqQrySPBMInvestorPortfDef(QrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef)
    {
        return _qrySPBMInvestorPortfDefProcessor.ReqQrySPBMInvestorPortfDef(qrySPBMInvestorPortfDef);
    }

    public void OnRspQrySPBMInvestorPortfDef(CThostFtdcSPBMInvestorPortfDefField spbmInvestorPortfDef, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMInvestorPortfDefProcessor.OnRspQrySPBMInvestorPortfDef(spbmInvestorPortfDef, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorProdSPBMDetail(QryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail)
    {
        return _qryInvestorProdSPBMDetailProcessor.ReqQryInvestorProdSPBMDetail(qryInvestorProdSPBMDetail);
    }

    public void OnRspQryInvestorProdSPBMDetail(CThostFtdcInvestorProdSPBMDetailField investorProdSPBMDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorProdSPBMDetailProcessor.OnRspQryInvestorProdSPBMDetail(investorProdSPBMDetail, rspInfo, requestId, isLast);
    }

    public int ReqQrySPBMAddOnInterParameter(QrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter)
    {
        return _qrySPBMAddOnInterParameterProcessor.ReqQrySPBMAddOnInterParameter(qrySPBMAddOnInterParameter);
    }

    public void OnRspQrySPBMAddOnInterParameter(CThostFtdcSPBMAddOnInterParameterField spbmAddOnInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySPBMAddOnInterParameterProcessor.OnRspQrySPBMAddOnInterParameter(spbmAddOnInterParameter, rspInfo, requestId, isLast);
    }
}