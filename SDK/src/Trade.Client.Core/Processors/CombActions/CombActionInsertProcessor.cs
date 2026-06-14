using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.CombActions;

/// <summary>
/// 组合操作录入处理器
/// </summary>
internal class CombActionInsertProcessor(ClientContext context)
    : OnRspProcessor<InputCombActionField>(context, "组合操作录入", VersionType.Multiple)
{
    public void OnRspCombActionInsert(CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputCombAction, rspInfo, requestId, isLast);
    }

    public void OnRtnCombAction(CThostFtdcCombActionField combAction)
    {
        _context.LogInformation("组合通知：{InstrumentId},{CombActionRef}",
             combAction.InstrumentId, combAction.CombActionRef);
    }

    public void OnErrRtnCombActionInsert(CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("申请组合录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public int ReqCombActionInsert(InputCombActionField inputCombAction)
    {
        inputCombAction.BrokerId = GetBrokerId(inputCombAction.BrokerId);
        inputCombAction.InvestorId = GetUserId(inputCombAction.InvestorId);

        return FireRequest((api, requestId) => api.ReqCombActionInsert(inputCombAction.GetMapField(), requestId));
    }
}