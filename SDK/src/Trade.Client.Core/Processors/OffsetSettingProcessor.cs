using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.OffsetSetting;

namespace Trade.Client.Core.Processors;

internal class OffsetSettingProcessor(ClientContext context)
{
    private readonly QryOffsetSettingProcessor _qryOffsetSettingProcessor = new(context);
    private readonly OffsetSettingInsertProcessor _offsetSettingInsertProcessor = new(context);
    private readonly OffsetSettingCancelProcessor _offsetSettingCancelProcessor = new(context);

    #region 查询相关
    public int ReqQryOffsetSetting(QryOffsetSettingField qryOffsetSetting)
    {
        return _qryOffsetSettingProcessor.ReqQryOffsetSetting(qryOffsetSetting);
    }

    public void OnRspQryOffsetSetting(CThostFtdcOffsetSettingField offsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryOffsetSettingProcessor.OnRspQryOffsetSetting(offsetSetting, rspInfo, requestId, isLast);
    }
    #endregion

    #region 对冲设置相关
    public int ReqOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
        return _offsetSettingInsertProcessor.ReqOffsetSetting(inputOffsetSetting);
    }

    public void OnRspOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _offsetSettingInsertProcessor.OnRspOffsetSetting(inputOffsetSetting, rspInfo, requestId, isLast);
    }

    public void OnRtnOffsetSetting(CThostFtdcOffsetSettingField offsetSetting)
    {
        _offsetSettingInsertProcessor.OnRtnOffsetSetting(offsetSetting);
    }

    public void OnErrRtnOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo)
    {
        _offsetSettingInsertProcessor.OnErrRtnOffsetSetting(inputOffsetSetting, rspInfo);
    }
    #endregion

    #region 对冲设置撤销相关
    public int ReqCancelOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
        return _offsetSettingCancelProcessor.ReqCancelOffsetSetting(inputOffsetSetting);
    }

    public void OnRspCancelOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _offsetSettingCancelProcessor.OnRspCancelOffsetSetting(inputOffsetSetting, rspInfo, requestId, isLast);
    }

    public void OnErrRtnCancelOffsetSetting(CThostFtdcCancelOffsetSettingField cancelOffsetSetting, CThostFtdcRspInfoField rspInfo)
    {
        _offsetSettingCancelProcessor.OnErrRtnCancelOffsetSetting(cancelOffsetSetting, rspInfo);
    }
    #endregion
} 