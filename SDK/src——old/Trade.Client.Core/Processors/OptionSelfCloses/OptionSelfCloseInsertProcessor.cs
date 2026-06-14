using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OptionSelfCloses;

/// <summary>
/// 期权自对冲录入处理器
/// </summary>
internal class OptionSelfCloseInsertProcessor(ClientContext context)
    : OnRspProcessor<InputOptionSelfCloseField>(context, "期权自对冲录入", VersionType.Multiple)
{
    public void OnRspOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputOptionSelfClose, rspInfo, requestId, isLast);
    }

    public int ReqOptionSelfCloseInsert(InputOptionSelfCloseField inputOptionSelfClose)
    {
        inputOptionSelfClose.BrokerId = GetBrokerId(inputOptionSelfClose.BrokerId);
        inputOptionSelfClose.InvestorId = GetUserId(inputOptionSelfClose.InvestorId);

        return FireRequest((api, requestId) => api.ReqOptionSelfCloseInsert(inputOptionSelfClose.GetMapField(), requestId));
    }
}