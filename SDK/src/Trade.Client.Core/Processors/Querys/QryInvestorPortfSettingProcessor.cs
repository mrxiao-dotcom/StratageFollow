using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;

internal class QryInvestorPortfSettingProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorPortfSettingField>(context, "投资者新组保设置查询")
{
    public int ReqQryInvestorPortfSetting(QryInvestorPortfSettingField qryInvestorPortfSetting)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorPortfSetting(qryInvestorPortfSetting.GetMapField(), requestId));
    }

    public void OnRspQryInvestorPortfSetting(CThostFtdcInvestorPortfSettingField investorPortfSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorPortfSetting, rspInfo, requestId, isLast);
    }
}