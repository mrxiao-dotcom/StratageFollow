using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.CombActions;
internal class QryCombPromotionParamProcessor(ClientContext context)
    : OnRspQryListResultProcessor<CombPromotionParamField>(context, "组合优惠比例", VersionType.Multiple)
{
    public int ReqQryCombPromotionParam(QryCombPromotionParamField qryCombPromotionParam)
    {
        return FireQryRequest((api, requestId) => api.ReqQryCombPromotionParam(qryCombPromotionParam.GetMapField(), requestId));
    }

    public void OnRspQryCombPromotionParam(CThostFtdcCombPromotionParamField combPromotionParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(combPromotionParam, rspInfo, requestId, isLast);
    }
}
