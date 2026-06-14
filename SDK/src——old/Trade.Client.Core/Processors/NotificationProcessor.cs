using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Notifications;

namespace Trade.Client.Core.Processors;

internal class NotificationProcessor(ClientContext context)
{
    private readonly QryNoticeProcessor _qryNoticeProcessor = new(context);
    private readonly QryTradingNoticeProcessor _qryTradingNoticeProcessor = new(context);

    public int ReqQryNotice(QryNoticeField qryNotice)
    {
        return _qryNoticeProcessor.ReqQryNotice(qryNotice);
    }

    public int ReqQryTradingNotice(QryTradingNoticeField qryTradingNotice)
    {
        return _qryTradingNoticeProcessor.ReqQryTradingNotice(qryTradingNotice);
    }

    public void OnRspQryNotice(CThostFtdcNoticeField notice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryNoticeProcessor.OnRspQryNotice(notice, rspInfo, requestId, isLast);
    }

    public void OnRspQryTradingNotice(CThostFtdcTradingNoticeField tradingNotice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryTradingNoticeProcessor.OnRspQryTradingNotice(tradingNotice, rspInfo, requestId, isLast);
    }

    public void OnRtnBulletin(CThostFtdcBulletinField bulletin)
    {
        context.LogInformation("交易所公告通知：{Content}",
            bulletin.Content);
    }

    public void OnRtnTradingNotice(CThostFtdcTradingNoticeInfoField tradingNoticeInfo)
    {
        context.LogInformation("交易提示信息通知：{FieldContent}",
             tradingNoticeInfo.FieldContent);
    }

    public void OnRspError(CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("错误应答:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],RequestID[{RequestId}],IsLast[{IsLast}]",
            rspInfoField.ErrorMsg, rspInfo.ErrorId, requestId, isLast);
    }
}