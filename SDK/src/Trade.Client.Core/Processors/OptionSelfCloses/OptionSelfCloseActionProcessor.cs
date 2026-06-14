using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OptionSelfCloses;

/// <summary>
/// 期权自对冲操作处理器
/// </summary>
internal class OptionSelfCloseActionProcessor(ClientContext context)
    : OnRspProcessor<InputOptionSelfCloseActionField>(context, "期权自对冲操作", VersionType.Multiple)
{
    public void OnRspOptionSelfCloseAction(CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputOptionSelfCloseAction, rspInfo, requestId, isLast);
    }

    public int ReqOptionSelfCloseAction(InputOptionSelfCloseActionField inputOptionSelfCloseAction)
    {
        inputOptionSelfCloseAction.BrokerId = GetBrokerId(inputOptionSelfCloseAction.BrokerId);
        inputOptionSelfCloseAction.InvestorId = GetUserId(inputOptionSelfCloseAction.InvestorId);

        return FireRequest((api, requestId) => api.ReqOptionSelfCloseAction(inputOptionSelfCloseAction.GetMapField(), requestId));
    }
}