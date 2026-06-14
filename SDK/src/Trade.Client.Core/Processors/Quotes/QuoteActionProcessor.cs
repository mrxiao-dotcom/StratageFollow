using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Quotes;

/// <summary>
/// 报价操作处理器
/// </summary>
internal class QuoteActionProcessor(ClientContext context)
 : OnRspProcessor<InputQuoteActionField>(context, "报价操作", VersionType.Multiple)
{
    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="inputQuoteAction">报价操作信息</param>
    /// <returns>请求编号</returns>
    public int ReqQuoteAction(InputQuoteActionField inputQuoteAction)
    {
        inputQuoteAction.BrokerId = GetBrokerId(inputQuoteAction.BrokerId);
        inputQuoteAction.InvestorId = GetUserId(inputQuoteAction.InvestorId);

        return FireRequest((api, requestId) => api.ReqQuoteAction(inputQuoteAction.GetMapField(), requestId));
    }

    /// <summary>
    /// 报价操作请求响应
    /// </summary>
    public void OnRspQuoteAction(CThostFtdcInputQuoteActionField inputQuoteAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputQuoteAction, rspInfo, requestId, isLast);
    }

    /// <summary>
    /// 报价操作错误回报
    /// </summary>
    public void OnErrRtnQuoteAction(CThostFtdcInputQuoteActionField inputQuoteAction, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("报价操作错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }
}