using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QrySPBMInvestorPortfDefProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMInvestorPortfDefField>(context, "查询投资者SPBM组合保证金定义")
{
    public int ReqQrySPBMInvestorPortfDef(QrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef)
    {
        qrySPBMInvestorPortfDef.BrokerId = GetBrokerId(qrySPBMInvestorPortfDef.BrokerId);
        qrySPBMInvestorPortfDef.InvestorId = GetUserId(qrySPBMInvestorPortfDef.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQrySPBMInvestorPortfDef(qrySPBMInvestorPortfDef.GetMapField(), requestId));
    }

    public void OnRspQrySPBMInvestorPortfDef(CThostFtdcSPBMInvestorPortfDefField spbmInvestorPortfDef, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmInvestorPortfDef, rspInfo, requestId, isLast);
    }
}