using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Cfmmcts;

namespace Trade.Client.Core.Processors;

internal class CfmmctProcessor(ClientContext context)
{
    private readonly QryCFMMCTradingAccountTokenProcessor _qryCFMMCTradingAccountTokenProcessor = new(context);
    private readonly QryCFMMCTradingAccountKeyProcessor _qryCFMMCTradingAccountKeyProcessor = new(context);

    public void OnRtnCFMMCTradingAccountToken(CThostFtdcCFMMCTradingAccountTokenField cFMMCTradingAccountToken)
    {
        _qryCFMMCTradingAccountTokenProcessor.OnRtnCFMMCTradingAccountToken(cFMMCTradingAccountToken);
    }

    public void OnRspQueryCFMMCTradingAccountToken(CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryCFMMCTradingAccountTokenProcessor.OnRspQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken, rspInfo, requestId, isLast);
    }

    public int ReqQueryCFMMCTradingAccountToken(QueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken)
    {
        return _qryCFMMCTradingAccountTokenProcessor.ReqQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken);
    }

    public void OnRspQryCFMMCTradingAccountKey(CThostFtdcCFMMCTradingAccountKeyField cFMMCTradingAccountKey, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryCFMMCTradingAccountKeyProcessor.OnRspQryCFMMCTradingAccountKey(cFMMCTradingAccountKey, rspInfo, requestId, isLast);
    }

    public int ReqQryCFMMCTradingAccountKey(QryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey)
    {
        return _qryCFMMCTradingAccountKeyProcessor.ReqQryCFMMCTradingAccountKey(qryCFMMCTradingAccountKey);
    }
}