using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class QryContractBankProcessor(ClientContext context) :
    OnRspProcessor<ContractBankField>(context, "查询签约银行")
{
    public void OnRspQryContractBank(CThostFtdcContractBankField contractBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(contractBank, rspInfo, requestId, isLast);
    }

    public int ReqQryContractBank(QryContractBankField qryContractBank)
    {
        qryContractBank.BrokerId = GetBrokerId(qryContractBank.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQryContractBank(qryContractBank.GetMapField(), requestId));
    }
}