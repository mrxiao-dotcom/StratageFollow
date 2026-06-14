using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Auths;
internal class GenUserTextProcessor(ClientContext context) :
    OnRspProcessor<RspGenUserTextField>(context, "生成用户短信验证码")
{
    public void OnRspGenUserText(CThostFtdcRspGenUserTextField rspGenUserText, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rspGenUserText, rspInfo, requestId, isLast);
    }

    public int ReqGenUserText(ReqGenUserTextField reqGenUserText)
    {
        reqGenUserText.BrokerId = GetBrokerId(reqGenUserText.BrokerId);
        reqGenUserText.UserId = GetUserId(reqGenUserText.UserId);

        return FireRequest((api, requestId) => api.ReqGenUserText(reqGenUserText.GetMapField(), requestId));
    }
}