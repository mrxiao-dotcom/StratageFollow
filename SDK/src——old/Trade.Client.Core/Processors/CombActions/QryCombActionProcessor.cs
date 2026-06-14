using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.CombActions;

internal class QryCombActionProcessor(ClientContext context)
    : OnRspQryListResultProcessor<CombActionField>(context, "查询申请组合", VersionType.Multiple)
{
    public int ReqQryCombAction(QryCombActionField qryCombAction)
    {
        return FireQryRequest((api, requestId) => api.ReqQryCombAction(qryCombAction.GetMapField(), requestId));
    }

    public void OnRspQryCombAction(CThostFtdcCombActionField combAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(combAction, rspInfo, requestId, isLast);
    }
}