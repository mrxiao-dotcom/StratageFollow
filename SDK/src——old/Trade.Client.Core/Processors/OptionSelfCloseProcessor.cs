using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.OptionSelfCloses;

namespace Trade.Client.Core.Processors;

internal class OptionSelfCloseProcessor(ClientContext context)
{
    private readonly QryOptionInstrCommRateProcessor _qryOptionInstrCommRateProcessor = new(context);
    private readonly QryOptionInstrTradeCostProcessor _qryOptionInstrTradeCostProcessor = new(context);
    private readonly QryOptionSelfCloseProcessor _qryOptionSelfCloseProcessor = new(context);
    private readonly OptionSelfCloseInsertProcessor _optionSelfCloseInsertProcessor = new(context);
    private readonly OptionSelfCloseActionProcessor _optionSelfCloseActionProcessor = new(context);

    public void OnRspOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseInsertProcessor.OnRspOptionSelfCloseInsert(inputOptionSelfClose, rspInfo, requestId, isLast);
    }

    public void OnRspOptionSelfCloseAction(CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseActionProcessor.OnRspOptionSelfCloseAction(inputOptionSelfCloseAction, rspInfo, requestId, isLast);
    }

    public void OnRtnOptionSelfClose(CThostFtdcOptionSelfCloseField optionSelfClose)
    {
        context.LogInformation("期权自对冲通知：{InstrumentId},{OptionSelfCloseRef}",
             optionSelfClose.InstrumentId, optionSelfClose.OptionSelfCloseRef);
    }

    public void OnErrRtnOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期权自对冲录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnErrRtnOptionSelfCloseAction(CThostFtdcOptionSelfCloseActionField optionSelfCloseAction, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期权自对冲操作错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public int ReqQryOptionInstrTradeCost(QryOptionInstrTradeCostField qryOptionInstrTradeCost)
    {
        return _qryOptionInstrTradeCostProcessor.ReqQryOptionInstrTradeCost(qryOptionInstrTradeCost);
    }

    public void OnRspQryOptionInstrTradeCost(CThostFtdcOptionInstrTradeCostField optionInstrTradeCost, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryOptionInstrTradeCostProcessor.OnRspQryOptionInstrTradeCost(optionInstrTradeCost, rspInfo, requestId, isLast);
    }

    public int ReqQryOptionInstrCommRate(QryOptionInstrCommRateField qryOptionInstrCommRate)
    {
        return _qryOptionInstrCommRateProcessor.ReqQryOptionInstrCommRate(qryOptionInstrCommRate);
    }

    public void OnRspQryOptionInstrCommRate(CThostFtdcOptionInstrCommRateField optionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryOptionInstrCommRateProcessor.OnRspQryOptionInstrCommRate(optionInstrCommRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryOptionSelfClose(CThostFtdcOptionSelfCloseField optionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryOptionSelfCloseProcessor.OnRspQryOptionSelfClose(optionSelfClose, rspInfo, requestId, isLast);
    }

    public int ReqQryOptionSelfClose(QryOptionSelfCloseField qryOptionSelfClose)
    {
        return _qryOptionSelfCloseProcessor.ReqQryOptionSelfClose(qryOptionSelfClose);
    }

    public int ReqOptionSelfCloseInsert(InputOptionSelfCloseField inputOptionSelfClose)
    {
        return _optionSelfCloseInsertProcessor.ReqOptionSelfCloseInsert(inputOptionSelfClose);
    }

    public int ReqOptionSelfCloseAction(InputOptionSelfCloseActionField inputOptionSelfCloseAction)
    {
        return _optionSelfCloseActionProcessor.ReqOptionSelfCloseAction(inputOptionSelfCloseAction);
    }
}