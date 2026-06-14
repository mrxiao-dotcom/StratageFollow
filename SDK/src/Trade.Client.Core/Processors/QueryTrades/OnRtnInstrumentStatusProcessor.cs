using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class OnRtnInstrumentStatusProcessor(ClientContext context)
{
    public void OnRtnInstrumentStatus(CThostFtdcInstrumentStatusField instrumentStatus)
    {
        context.DebugInformation("合约交易状态通知：{InstrumentId},{EnterTime},{InstrumentStatus}",
             instrumentStatus.InstrumentId, instrumentStatus.EnterTime, instrumentStatus.InstrumentStatus);

        var status = new InstrumentStatusField(context.ClientSetting.TradeVersion, instrumentStatus);

        context.HandleCallBack(status);
    }
}
