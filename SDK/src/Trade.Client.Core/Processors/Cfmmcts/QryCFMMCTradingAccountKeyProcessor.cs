using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Cfmmcts;
internal class QryCFMMCTradingAccountKeyProcessor(ClientContext context)
    : OnRspProcessor<CFMMCTradingAccountKeyField>(context, "查询保证金监管系统经纪公司资金账户密钥")
{
    public void OnRspQryCFMMCTradingAccountKey(CThostFtdcCFMMCTradingAccountKeyField cFMMCTradingAccountKey, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(cFMMCTradingAccountKey, rspInfo, requestId, isLast);
    }

    public int ReqQryCFMMCTradingAccountKey(QryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey)
    {
        qryCFMMCTradingAccountKey.BrokerId = GetBrokerId(qryCFMMCTradingAccountKey.BrokerId);
        qryCFMMCTradingAccountKey.InvestorId = GetUserId(qryCFMMCTradingAccountKey.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryCFMMCTradingAccountKey(qryCFMMCTradingAccountKey.GetMapField(), requestId));
    }
}