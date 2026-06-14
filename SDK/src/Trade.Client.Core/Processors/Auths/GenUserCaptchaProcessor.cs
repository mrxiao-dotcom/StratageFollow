using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Auths;
internal class GenUserCaptchaProcessor(ClientContext context) :
    OnRspProcessor<RspGenUserCaptchaField>(context, "生成用户图形验证码")
{
    public void OnRspGenUserCaptcha(CThostFtdcRspGenUserCaptchaField rspGenUserCaptcha, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rspGenUserCaptcha, rspInfo, requestId, isLast);
    }

    public int ReqGenUserCaptcha(ReqGenUserCaptchaField reqGenUserCaptcha)
    {
        reqGenUserCaptcha.BrokerId = GetBrokerId(reqGenUserCaptcha.BrokerId);
        reqGenUserCaptcha.UserId = GetUserId(reqGenUserCaptcha.UserId);

        return FireRequest((api, requestId) => api.ReqGenUserCaptcha(reqGenUserCaptcha.GetMapField(), requestId));
    }
}