using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Quotes;

namespace Trade.Client.Core.Processors;

internal class QuoteProcessor(ClientContext context)
{
    private readonly QryQuoteProcessor _qryQuoteProcessor = new(context);
    private readonly QryForQuoteProcessor _qryForQuoteProcessor = new(context);
    private readonly ForQuoteInsertProcessor _forQuoteInsertProcessor = new(context);
    private readonly QuoteInsertProcessor _quoteInsertProcessor = new(context);
    private readonly QuoteActionProcessor _quoteActionProcessor = new(context);

    public void OnRspForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _forQuoteInsertProcessor.OnRspForQuoteInsert(inputForQuote, rspInfo, requestId, isLast);
    }

    public int ReqForQuoteInsert(InputForQuoteField inputForQuote)
    {
        return _forQuoteInsertProcessor.ReqForQuoteInsert(inputForQuote);
    }

    public void OnRspQuoteInsert(CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteInsertProcessor.OnRspQuoteInsert(inputQuote, rspInfo, requestId, isLast);
    }

    public int ReqQuoteInsert(InputQuoteField inputQuote)
    {
        return _quoteInsertProcessor.ReqQuoteInsert(inputQuote);
    }

    public void OnRspQuoteAction(CThostFtdcInputQuoteActionField inputQuoteAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteActionProcessor.OnRspQuoteAction(inputQuoteAction, rspInfo, requestId, isLast);
    }

    public int ReqQuoteAction(InputQuoteActionField inputQuoteAction)
    {
        return _quoteActionProcessor.ReqQuoteAction(inputQuoteAction);
    }

    public void OnRtnQuote(CThostFtdcQuoteField quote)
    {
        context.LogInformation("s报价通知：{InstrumentId},{QuoteRef}",
            quote.InstrumentId, quote.QuoteRef);
    }

    public void OnErrRtnQuoteInsert(CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("报价录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnErrRtnQuoteAction(CThostFtdcQuoteActionField quoteAction, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("报价操作错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnRtnForQuoteRsp(CThostFtdcForQuoteRspField forQuoteRsp)
    {
        context.LogInformation("询价通知：{InstrumentId},{ForQuoteSysId}",
            forQuoteRsp.InstrumentId, forQuoteRsp.ForQuoteSysId);
    }

    public void OnErrRtnForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("询价录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
            rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnRspQryForQuote(CThostFtdcForQuoteField forQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryForQuoteProcessor.OnRspQryForQuote(forQuote, rspInfo, requestId, isLast);
    }

    public int ReqQryForQuote(QryForQuoteField qryForQuote)
    {
        return _qryForQuoteProcessor.ReqQryForQuote(qryForQuote);
    }

    public void OnRspQryQuote(CThostFtdcQuoteField quote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryQuoteProcessor.OnRspQryQuote(quote, rspInfo, requestId, isLast);
    }

    public int ReqQryQuote(QryQuoteField qryQuote)
    {
        return _qryQuoteProcessor.ReqQryQuote(qryQuote);
    }
}