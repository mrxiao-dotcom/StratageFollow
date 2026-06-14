using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class QryTransferSerialProcessor(ClientContext context) :
    OnRspQryListResultProcessor<TransferSerialField>(context, "查询转账流水")
{
    public void OnRspQryTransferSerial(CThostFtdcTransferSerialField transferSerial, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(transferSerial, rspInfo, requestId, isLast);
    }

    public int ReqQryTransferSerial(QryTransferSerialField qryTransferSerial)
    {
        qryTransferSerial.BrokerId = GetBrokerId(qryTransferSerial.BrokerId);
        qryTransferSerial.AccountId = GetUserId(qryTransferSerial.AccountId);

        return FireQryRequest((api, requestId) => api.ReqQryTransferSerial(qryTransferSerial.GetMapField(), requestId));
    }
}