using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OffsetSetting;
internal class OffsetSettingInsertProcessor(ClientContext context) : Processor(context, "对冲设置")
{
    public void OnErrRtnOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var input = new InputOffsetSettingField(inputOffsetSetting);

        _context.LogInformation("对冲设置错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],InstrumentId[{InstrumentId}],OffsetType[{OffsetType}]",
                         rspInfoField.ErrorMsg, rspInfoField.ErrorId,
                         input.InstrumentId, input.OffsetType);

        _context.HandleCallBack(input, rspInfoField);
    }

    public void OnRspOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var input = new InputOffsetSettingField(inputOffsetSetting);

        _context.LogInformation("对冲设置错误:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],RequestID[{RequestId}],IsLast[{IsLast}],InstrumentId[{InstrumentId}],OffsetType[{OffsetType}]",
                         rspInfoField.ErrorMsg, rspInfoField.ErrorId, requestId, isLast,
                         input.InstrumentId, input.OffsetType);

        _context.HandleCallBack(input, rspInfoField);
    }

    public void OnRtnOffsetSetting(CThostFtdcOffsetSettingField offsetSetting)
    {
        var offsetSettingInfo = new OffsetSettingField(offsetSetting);

        _context.LogInformation("对冲设置回报：{InstrumentId},{OffsetType},{Volume},{IsOffset},{ExecResult}",
            offsetSettingInfo.InstrumentId, offsetSettingInfo.OffsetType, offsetSettingInfo.Volume, offsetSettingInfo.IsOffset, offsetSettingInfo.ExecResult);

        _context.HandleCallBack(offsetSettingInfo);
    }

    public int ReqOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
        inputOffsetSetting.BrokerId = GetBrokerId(inputOffsetSetting.BrokerId);
        inputOffsetSetting.InvestorId = GetUserId(inputOffsetSetting.InvestorId);

        _context.LogInformation("请求对冲设置：{InstrumentId},{OffsetType},{Volume},{IsOffset}",
                    inputOffsetSetting.InstrumentId, inputOffsetSetting.OffsetType, inputOffsetSetting.Volume, inputOffsetSetting.IsOffset);

        return FireRequest((api, requestId) => api.ReqOffsetSetting(inputOffsetSetting.GetMapField(), requestId));
    }
} 