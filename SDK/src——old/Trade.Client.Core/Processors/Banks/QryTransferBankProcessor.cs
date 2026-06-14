using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class QryTransferBankProcessor(ClientContext context) :
    OnRspQryListResultProcessor<TransferBankField>(context, "查询转账银行")
{
    public void OnRspQryTransferBank(CThostFtdcTransferBankField transferBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(transferBank, rspInfo, requestId, isLast);
    }

    public int ReqQryTransferBank(QryTransferBankField qryTransferBank)
    {
        return FireQryRequest((api, requestId) => api.ReqQryTransferBank(qryTransferBank.GetMapField(), requestId));
    }
}
