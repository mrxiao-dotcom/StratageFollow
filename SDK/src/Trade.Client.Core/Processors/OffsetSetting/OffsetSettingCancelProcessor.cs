using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OffsetSetting;
internal class OffsetSettingCancelProcessor(ClientContext context) : Processor(context, "对冲设置撤销")
{
    public void OnErrRtnCancelOffsetSetting(CThostFtdcCancelOffsetSettingField cancelOffsetSetting, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var input = new CancelOffsetSettingField(cancelOffsetSetting);

        _context.LogInformation("对冲设置撤销错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],InstrumentId[{InstrumentId}],OffsetType[{OffsetType}]",
                         rspInfoField.ErrorMsg, rspInfoField.ErrorId,
                         input.InstrumentId, input.OffsetType);

        _context.HandleCallBack(input, rspInfoField);
    }

    public void OnRspCancelOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var input = new InputOffsetSettingField(inputOffsetSetting);

        _context.LogInformation("对冲设置撤销错误:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],RequestID[{RequestId}],IsLast[{IsLast}],InstrumentId[{InstrumentId}],OffsetType[{OffsetType}]",
                         rspInfoField.ErrorMsg, rspInfoField.ErrorId, requestId, isLast,
                         input.InstrumentId, input.OffsetType);

        _context.HandleCallBack(input, rspInfoField);
    }

    public int ReqCancelOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
        inputOffsetSetting.BrokerId = GetBrokerId(inputOffsetSetting.BrokerId);
        inputOffsetSetting.InvestorId = GetUserId(inputOffsetSetting.InvestorId);

        _context.LogInformation("请求对冲设置撤销：{InstrumentId},{OffsetType},{Volume},{IsOffset}",
                    inputOffsetSetting.InstrumentId, inputOffsetSetting.OffsetType, inputOffsetSetting.Volume, inputOffsetSetting.IsOffset);

        return FireRequest((api, requestId) => api.ReqCancelOffsetSetting(inputOffsetSetting.GetMapField(), requestId));
    }
} 