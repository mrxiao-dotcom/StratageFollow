using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OffsetSetting;
internal class QryOffsetSettingProcessor(ClientContext context)
 : OnRspQryListResultProcessor<OffsetSettingField>(context, "查询对冲设置", VersionType.Multiple)
{
    public void OnRspQryOffsetSetting(CThostFtdcOffsetSettingField offsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(offsetSetting, rspInfo, requestId, isLast);
    }

    public int ReqQryOffsetSetting(QryOffsetSettingField qryOffsetSetting)
    {
        qryOffsetSetting.BrokerId = GetBrokerId(qryOffsetSetting.BrokerId);
        qryOffsetSetting.InvestorId = GetUserId(qryOffsetSetting.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryOffsetSetting(qryOffsetSetting.GetMapField(), requestId));
    }
} 