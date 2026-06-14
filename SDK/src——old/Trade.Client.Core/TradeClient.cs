using Ctp.Sdk.Data.Fields;
using Microsoft.Extensions.Logging;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Settings;

namespace Trade.Client.Core;

/// <summary>
/// CTP交易客户端，提供期货交易相关的功能接口
/// </summary>
/// <remarks>
/// 构造函数
/// </remarks>
/// <param name="clientSetting"></param>
/// <param name="logger"></param>
public class TradeClient(ClientSetting clientSetting, ILogger<TradeClient> logger) : ITradeClient
{
    private const int NotLogined = -1;

    private readonly TradeClientCore _tradeClientCore = new(clientSetting, logger);

    /// <summary>
    /// 客户端的上下文
    /// </summary>
    public IClientContext ClientContext => _tradeClientCore.ClientContext;

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    public string GetApiVersion()
    {
        return _tradeClientCore.GetApiVersion();
    }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    public FrontInfoField GetFrontInfo()
    {
        return _tradeClientCore.GetFrontInfo();
    }

    /// <summary>
    /// 初始化API实例并连接CTP登录
    /// </summary>
    public void Start()
    {
        _tradeClientCore.Start();
    }

    /// <summary>
    /// 退出登录CTP，并销毁API实例
    /// </summary>
    public void Stop()
    {
        _tradeClientCore.Stop();
    }

    /// <summary>
    /// 用户口令更新请求
    /// </summary>
    /// <param name="userPasswordUpdate"></param>
    /// <returns></returns>
    public int ReqUserPasswordUpdate(UserPasswordUpdateField userPasswordUpdate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqUserPasswordUpdate(userPasswordUpdate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 资金账户口令更新请求
    /// </summary>
    /// <param name="tradingAccountPasswordUpdate"></param>
    /// <returns></returns>
    public int ReqTradingAccountPasswordUpdate(TradingAccountPasswordUpdateField tradingAccountPasswordUpdate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqTradingAccountPasswordUpdate(tradingAccountPasswordUpdate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询资金账户请求
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <returns></returns>
    public int ReqQryTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryTradingAccount(qryTradingAccount);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者信息请求
    /// </summary>
    /// <param name="qryInvestor"></param>
    /// <returns></returns>
    public int ReqQryInvestor(QryInvestorField qryInvestor)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestor(qryInvestor);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询用户当前支持的认证模式
    /// </summary>
    /// <param name="reqUserAuthMethod"></param>
    /// <returns></returns>
    public int ReqUserAuthMethod(ReqUserAuthMethodField reqUserAuthMethod)
    {
        return _tradeClientCore.ReqUserAuthMethod(reqUserAuthMethod);
    }

    /// <summary>
    /// 用户发出获取图形验证码请求
    /// </summary>
    /// <param name="reqGenUserCaptcha"></param>
    /// <returns></returns>
    public int ReqGenUserCaptcha(ReqGenUserCaptchaField reqGenUserCaptcha)
    {
        return _tradeClientCore.ReqGenUserCaptcha(reqGenUserCaptcha);
    }

    /// <summary>
    /// 用户发出获取短信验证码请求
    /// </summary>
    /// <param name="reqGenUserText"></param>
    /// <returns></returns>
    public int ReqGenUserText(ReqGenUserTextField reqGenUserText)
    {
        return _tradeClientCore.ReqGenUserText(reqGenUserText);
    }

    /// <summary>
    /// 用户发出带有图片验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithCaptcha"></param>
    /// <returns></returns>
    public int ReqUserLoginWithCaptcha(ReqUserLoginWithCaptchaField reqUserLoginWithCaptcha)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 用户发出带有短信验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithText"></param>
    /// <returns></returns>
    public int ReqUserLoginWithText(ReqUserLoginWithTextField reqUserLoginWithText)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 用户发出带有动态口令的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithOTP"></param>
    /// <returns></returns>
    public int ReqUserLoginWithOTP(ReqUserLoginWithOTPField reqUserLoginWithOTP)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 用户登出请求
    /// </summary>
    /// <param name="userLogout"></param>
    /// <returns></returns>
    public int ReqUserLogout(UserLogoutField userLogout)
    {
        return _tradeClientCore.ReqUserLogout(userLogout);
    }

    /// <summary>
    /// 报单录入请求
    /// </summary>
    /// <param name="inputOrder"></param>
    /// <returns></returns>
    public int ReqOrderInsert(InputOrderField inputOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqOrderInsert(inputOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 预埋单录入请求
    /// </summary>
    /// <param name="parkedOrder"></param>
    /// <returns></returns>
    public int ReqParkedOrderInsert(ParkedOrderField parkedOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqParkedOrderInsert(parkedOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 预埋撤单录入请求
    /// </summary>
    /// <param name="parkedOrderAction"></param>
    /// <returns></returns>
    public int ReqParkedOrderAction(ParkedOrderActionField parkedOrderAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqParkedOrderAction(parkedOrderAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="inputOrderAction"></param>
    /// <returns></returns>
    public int ReqOrderAction(InputOrderActionField inputOrderAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqOrderAction(inputOrderAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询最大报单数量请求
    /// </summary>
    /// <param name="qryMaxOrderVolume"></param>
    /// <returns></returns>
    public int ReqQryMaxOrderVolume(QryMaxOrderVolumeField qryMaxOrderVolume)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryMaxOrderVolume(qryMaxOrderVolume);
        }

        return NotLogined;
    }

    /// <summary>
    /// 投资者结算结果确认
    /// </summary>
    /// <param name="pSettlementInfoConfirm"></param>
    /// <returns></returns>
    public int ReqSettlementInfoConfirm(SettlementInfoConfirmField pSettlementInfoConfirm)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqSettlementInfoConfirm(pSettlementInfoConfirm);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求删除预埋单
    /// </summary>
    /// <param name="removeParkedOrder"></param>
    /// <returns></returns>
    public int ReqRemoveParkedOrder(RemoveParkedOrderField removeParkedOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqRemoveParkedOrder(removeParkedOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求删除预埋撤单
    /// </summary>
    /// <param name="removeParkedOrderAction"></param>
    /// <returns></returns>
    public int ReqRemoveParkedOrderAction(RemoveParkedOrderActionField removeParkedOrderAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqRemoveParkedOrderAction(removeParkedOrderAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 执行宣告录入请求
    /// </summary>
    /// <param name="inputExecOrder"></param>
    /// <returns></returns>
    public int ReqExecOrderInsert(InputExecOrderField inputExecOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqExecOrderInsert(inputExecOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 执行宣告操作请求
    /// </summary>
    /// <param name="inputExecOrderAction"></param>
    /// <returns></returns>
    public int ReqExecOrderAction(InputExecOrderActionField inputExecOrderAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqExecOrderAction(inputExecOrderAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="inputForQuote"></param>
    /// <returns></returns>
    public int ReqForQuoteInsert(InputForQuoteField inputForQuote)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqForQuoteInsert(inputForQuote);
        }

        return NotLogined;
    }

    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="inputQuote"></param>
    /// <returns></returns>
    public int ReqQuoteInsert(InputQuoteField inputQuote)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQuoteInsert(inputQuote);
        }

        return NotLogined;
    }

    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="inputQuoteAction"></param>
    /// <returns></returns>
    public int ReqQuoteAction(InputQuoteActionField inputQuoteAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQuoteAction(inputQuoteAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="inputBatchOrderAction"></param>
    /// <returns></returns>
    public int ReqBatchOrderAction(InputBatchOrderActionField inputBatchOrderAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqBatchOrderAction(inputBatchOrderAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 期权自对冲录入请求
    /// </summary>
    /// <param name="inputOptionSelfClose"></param>
    /// <returns></returns>
    public int ReqOptionSelfCloseInsert(InputOptionSelfCloseField inputOptionSelfClose)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqOptionSelfCloseInsert(inputOptionSelfClose);
        }

        return NotLogined;
    }

    /// <summary>
    /// 期权自对冲操作请求
    /// </summary>
    /// <param name="inputOptionSelfCloseAction"></param>
    /// <returns></returns>
    public int ReqOptionSelfCloseAction(InputOptionSelfCloseActionField inputOptionSelfCloseAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqOptionSelfCloseAction(inputOptionSelfCloseAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 申请组合录入请求
    /// </summary>
    /// <param name="inputCombAction"></param>
    /// <returns></returns>
    public int ReqCombActionInsert(InputCombActionField inputCombAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqCombActionInsert(inputCombAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询报单请求
    /// </summary>
    /// <param name="qryOrder"></param>
    /// <returns></returns>
    public int ReqQryOrder(QryOrderField qryOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryOrder(qryOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询成交请求
    /// </summary>
    /// <param name="qryTrade"></param>
    /// <returns></returns>
    public int ReqQryTrade(QryTradeField qryTrade)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryTrade(qryTrade);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者持仓请求
    /// </summary>
    /// <param name="qryInvestorPosition"></param>
    /// <returns></returns>
    public int ReqQryInvestorPosition(QryInvestorPositionField qryInvestorPosition)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorPosition(qryInvestorPosition);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询交易编码请求
    /// </summary>
    /// <param name="qryTradingCode"></param>
    /// <returns></returns>
    public int ReqQryTradingCode(QryTradingCodeField qryTradingCode)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryTradingCode(qryTradingCode);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询合约保证金率请求
    /// </summary>
    /// <param name="qryInstrumentMarginRate"></param>
    /// <returns></returns>
    public int ReqQryInstrumentMarginRate(QryInstrumentMarginRateField qryInstrumentMarginRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInstrumentMarginRate(qryInstrumentMarginRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询合约手续费率请求
    /// </summary>
    /// <param name="qryInstrumentCommissionRate"></param>
    /// <returns></returns>
    public int ReqQryInstrumentCommissionRate(QryInstrumentCommissionRateField qryInstrumentCommissionRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInstrumentCommissionRate(qryInstrumentCommissionRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询交易所请求
    /// </summary>
    /// <param name="qryExchange"></param>
    /// <returns></returns>
    public int ReqQryExchange(QryExchangeField qryExchange)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryExchange(qryExchange);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询产品请求
    /// </summary>
    /// <param name="qryProduct"></param>
    /// <returns></returns>
    public int ReqQryProduct(QryProductField qryProduct)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryProduct(qryProduct);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询合约请求
    /// </summary>
    /// <param name="qryInstrument"></param>
    /// <returns></returns>
    public int ReqQryInstrument(QryInstrumentField qryInstrument)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInstrument(qryInstrument);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询行情请求
    /// </summary>
    /// <param name="qryDepthMarketData"></param>
    /// <returns></returns>
    public int ReqQryDepthMarketData(QryDepthMarketDataField qryDepthMarketData)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryDepthMarketData(qryDepthMarketData);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者结算结果请求
    /// </summary>
    /// <param name="qrySettlementInfo"></param>
    /// <returns></returns>
    public int ReqQrySettlementInfo(QrySettlementInfoField qrySettlementInfo)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySettlementInfo(qrySettlementInfo);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询转账银行请求
    /// </summary>
    /// <param name="qryTransferBank"></param>
    /// <returns></returns>
    public int ReqQryTransferBank(QryTransferBankField qryTransferBank)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryTransferBank(qryTransferBank);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者持仓明细请求
    /// </summary>
    /// <param name="qryInvestorPositionDetail"></param>
    /// <returns></returns>
    public int ReqQryInvestorPositionDetail(QryInvestorPositionDetailField qryInvestorPositionDetail)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorPositionDetail(qryInvestorPositionDetail);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询客户通知请求
    /// </summary>
    /// <param name="qryNotice"></param>
    /// <returns></returns>
    public int ReqQryNotice(QryNoticeField qryNotice)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryNotice(qryNotice);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询结算信息确认请求
    /// </summary>
    /// <param name="qrySettlementInfoConfirm"></param>
    /// <returns></returns>
    public int ReqQrySettlementInfoConfirm(QrySettlementInfoConfirmField qrySettlementInfoConfirm)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySettlementInfoConfirm(qrySettlementInfoConfirm);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者持仓明细请求
    /// </summary>
    /// <param name="qryInvestorPositionCombineDetail"></param>
    /// <returns></returns>
    public int ReqQryInvestorPositionCombineDetail(QryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorPositionCombineDetail(qryInvestorPositionCombineDetail);
        }

        return NotLogined;
    }

    /// <summary>
    /// 期货发起银行资金转期货请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <returns></returns>
    public int ReqFromBankToFutureByFuture(ReqTransferField reqTransfer)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqFromBankToFutureByFuture(reqTransfer);
        }

        return NotLogined;
    }

    /// <summary>
    /// 期货发起期货资金转银行请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <returns></returns>
    public int ReqFromFutureToBankByFuture(ReqTransferField reqTransfer)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqFromFutureToBankByFuture(reqTransfer);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询监控中心用户令牌请求
    /// </summary>
    /// <param name="queryCFMMCTradingAccountToken"></param>
    /// <returns></returns>
    public int ReqQueryCFMMCTradingAccountToken(QueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken);
        }

        return NotLogined;
    }

    /// <summary>
    /// 期货发起查询银行账户请求
    /// </summary>
    /// <param name="reqQueryAccount"></param>
    /// <returns></returns>
    public int ReqQueryBankAccountMoneyByFuture(ReqQueryAccountField reqQueryAccount)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQueryBankAccountMoneyByFuture(reqQueryAccount);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询组合优惠参数请求
    /// </summary>
    /// <param name="qryCombPromotionParam"></param>
    /// <returns></returns>
    public int ReqQryCombPromotionParam(QryCombPromotionParamField qryCombPromotionParam)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryCombPromotionParam(qryCombPromotionParam);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询分类合约请求
    /// </summary>
    /// <param name="qryClassifiedInstrument"></param>
    /// <returns></returns>
    public int ReqQryClassifiedInstrument(QryClassifiedInstrumentField qryClassifiedInstrument)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryClassifiedInstrument(qryClassifiedInstrument);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者风险结算持仓请求
    /// </summary>
    /// <param name="qryRiskSettleInvstPosition"></param>
    /// <returns></returns>
    public int ReqQryRiskSettleInvstPosition(QryRiskSettleInvstPositionField qryRiskSettleInvstPosition)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRiskSettleInvstPosition(qryRiskSettleInvstPosition);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询风险结算产品状态请求
    /// </summary>
    /// <param name="qryRiskSettleProductStatus"></param>
    /// <returns></returns>
    public int ReqQryRiskSettleProductStatus(QryRiskSettleProductStatusField qryRiskSettleProductStatus)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRiskSettleProductStatus(qryRiskSettleProductStatus);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询SPBM期货合约参数请求
    /// </summary>
    /// <param name="qrySPBMFutureParameter"></param>
    /// <returns></returns>
    public int ReqQrySPBMFutureParameter(QrySPBMFutureParameterField qrySPBMFutureParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMFutureParameter(qrySPBMFutureParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询SPBM期权合约参数请求
    /// </summary>
    /// <param name="qrySPBMOptionParameter"></param>
    /// <returns></returns>
    public int ReqQrySPBMOptionParameter(QrySPBMOptionParameterField qrySPBMOptionParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMOptionParameter(qrySPBMOptionParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询SPBM品种内对锁仓折扣参数请求
    /// </summary>
    /// <param name="qrySPBMIntraParameter">查询SPBM品种内对锁仓折扣参数字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySPBMIntraParameter(QrySPBMIntraParameterField qrySPBMIntraParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMIntraParameter(qrySPBMIntraParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询SPBM跨品种抵扣参数请求
    /// </summary>
    /// <param name="qrySPBMInterParameter">查询SPBM跨品种抵扣参数字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySPBMInterParameter(QrySPBMInterParameterField qrySPBMInterParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMInterParameter(qrySPBMInterParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询SPBM组合保证金套餐请求
    /// </summary>
    /// <param name="qrySPBMPortfDefinition">查询SPBM组合保证金套餐字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySPBMPortfDefinition(QrySPBMPortfDefinitionField qrySPBMPortfDefinition)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMPortfDefinition(qrySPBMPortfDefinition);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者SPBM套餐选择请求
    /// </summary>
    /// <param name="qrySPBMInvestorPortfDef">查询投资者SPBM套餐选择字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySPBMInvestorPortfDef(QrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMInvestorPortfDef(qrySPBMInvestorPortfDef);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者新型组合保证金系数请求
    /// </summary>
    /// <param name="qryInvestorPortfMarginRatio">查询投资者新型组合保证金系数字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryInvestorPortfMarginRatio(QryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorPortfMarginRatio(qryInvestorPortfMarginRatio);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者产品SPBM明细请求
    /// </summary>
    /// <param name="qryInvestorProdSPBMDetail">查询投资者产品SPBM明细字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryInvestorProdSPBMDetail(QryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorProdSPBMDetail(qryInvestorProdSPBMDetail);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询监控中心用户密钥请求
    /// </summary>
    /// <param name="qryCFMMCTradingAccountKey">查询监控中心用户密钥字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryCFMMCTradingAccountKey(QryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryCFMMCTradingAccountKey(qryCFMMCTradingAccountKey);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询仓单折抵信息请求
    /// </summary>
    /// <param name="qryEWarrantOffset">查询仓单折抵信息字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryEWarrantOffset(QryEWarrantOffsetField qryEWarrantOffset)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryEWarrantOffset(qryEWarrantOffset);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资者品种/跨品种保证金请求
    /// </summary>
    /// <param name="qryInvestorProductGroupMargin">查询投资者品种/跨品种保证金字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryInvestorProductGroupMargin(QryInvestorProductGroupMarginField qryInvestorProductGroupMargin)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorProductGroupMargin(qryInvestorProductGroupMargin);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询交易所保证金率请求
    /// </summary>
    /// <param name="qryExchangeMarginRate">查询交易所保证金率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryExchangeMarginRate(QryExchangeMarginRateField qryExchangeMarginRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryExchangeMarginRate(qryExchangeMarginRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询交易所调整保证金率请求
    /// </summary>
    /// <param name="qryExchangeMarginRateAdjust">查询交易所调整保证金率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryExchangeMarginRateAdjust(QryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryExchangeMarginRateAdjust(qryExchangeMarginRateAdjust);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询汇率请求
    /// </summary>
    /// <param name="qryExchangeRate">查询汇率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryExchangeRate(QryExchangeRateField qryExchangeRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryExchangeRate(qryExchangeRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询二级代理操作员银期权限请求
    /// </summary>
    /// <param name="qrySecAgentACIdMap">查询二级代理操作员银期权限字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySecAgentACIdMap(QrySecAgentACIdMapField qrySecAgentACIdMap)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySecAgentACIdMap(qrySecAgentACIdMap);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询产品报价汇率请求
    /// </summary>
    /// <param name="qryProductExchRate">查询产品报价汇率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryProductExchRate(QryProductExchRateField qryProductExchRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryProductExchRate(qryProductExchRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询产品组请求
    /// </summary>
    /// <param name="qryProductGroup">查询产品组字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryProductGroup(QryProductGroupField qryProductGroup)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryProductGroup(qryProductGroup);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询做市商合约手续费率请求
    /// </summary>
    /// <param name="qryMMInstrumentCommissionRate">查询做市商合约手续费率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryMMInstrumentCommissionRate(QryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryMMInstrumentCommissionRate(qryMMInstrumentCommissionRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询做市商期权合约手续费请求
    /// </summary>
    /// <param name="qryMMOptionInstrCommRate">查询做市商期权合约手续费字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryMMOptionInstrCommRate(QryMMOptionInstrCommRateField qryMMOptionInstrCommRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryMMOptionInstrCommRate(qryMMOptionInstrCommRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询报单手续费率请求
    /// </summary>
    /// <param name="qryInstrumentOrderCommRate">查询报单手续费率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryInstrumentOrderCommRate(QryInstrumentOrderCommRateField qryInstrumentOrderCommRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInstrumentOrderCommRate(qryInstrumentOrderCommRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询资金账户请求
    /// </summary>
    /// <param name="qryTradingAccount">查询资金账户字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySecAgentTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySecAgentTradingAccount(qryTradingAccount);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询二级代理商资金校验模式请求
    /// </summary>
    /// <param name="qrySecAgentCheckMode">查询二级代理商资金校验模式字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySecAgentCheckMode(QrySecAgentCheckModeField qrySecAgentCheckMode)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySecAgentCheckMode(qrySecAgentCheckMode);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询二级代理商信息请求
    /// </summary>
    /// <param name="qrySecAgentTradeInfo">查询二级代理商信息字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQrySecAgentTradeInfo(QrySecAgentTradeInfoField qrySecAgentTradeInfo)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySecAgentTradeInfo(qrySecAgentTradeInfo);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询期权交易成本请求
    /// </summary>
    /// <param name="qryOptionInstrTradeCost">查询期权交易成本字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryOptionInstrTradeCost(QryOptionInstrTradeCostField qryOptionInstrTradeCost)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryOptionInstrTradeCost(qryOptionInstrTradeCost);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询期权合约手续费率请求
    /// </summary>
    /// <param name="qryOptionInstrCommRate">查询期权合约手续费率字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryOptionInstrCommRate(QryOptionInstrCommRateField qryOptionInstrCommRate)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryOptionInstrCommRate(qryOptionInstrCommRate);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询执行宣告请求
    /// </summary>
    /// <param name="qryExecOrder">查询执行宣告字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryExecOrder(QryExecOrderField qryExecOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryExecOrder(qryExecOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询询价请求
    /// </summary>
    /// <param name="qryForQuote">查询询价字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryForQuote(QryForQuoteField qryForQuote)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryForQuote(qryForQuote);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询报价请求
    /// </summary>
    /// <param name="qryQuote">查询报价字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryQuote(QryQuoteField qryQuote)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryQuote(qryQuote);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询期权自对冲请求
    /// </summary>
    /// <param name="qryOptionSelfClose">查询期权自对冲字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryOptionSelfClose(QryOptionSelfCloseField qryOptionSelfClose)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryOptionSelfClose(qryOptionSelfClose);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询投资单元请求
    /// </summary>
    /// <param name="qryInvestUnit">查询投资单元字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryInvestUnit(QryInvestUnitField qryInvestUnit)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestUnit(qryInvestUnit);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询组合合约安全系数请求
    /// </summary>
    /// <param name="qryCombInstrumentGuard">查询组合合约安全系数字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryCombInstrumentGuard(QryCombInstrumentGuardField qryCombInstrumentGuard)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryCombInstrumentGuard(qryCombInstrumentGuard);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询申请组合请求
    /// </summary>
    /// <param name="qryCombAction">查询申请组合字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryCombAction(QryCombActionField qryCombAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryCombAction(qryCombAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询转账流水请求
    /// </summary>
    /// <param name="qryTransferSerial">查询转账流水字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryTransferSerial(QryTransferSerialField qryTransferSerial)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryTransferSerial(qryTransferSerial);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询银期签约关系请求
    /// </summary>
    /// <param name="qryAccountregister">查询银期签约关系字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryAccountregister(QryAccountregisterField qryAccountregister)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryAccountregister(qryAccountregister);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询签约银行请求
    /// </summary>
    /// <param name="qryContractBank">查询签约银行字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryContractBank(QryContractBankField qryContractBank)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryContractBank(qryContractBank);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询预埋单请求
    /// </summary>
    /// <param name="qryParkedOrder">查询预埋单字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryParkedOrder(QryParkedOrderField qryParkedOrder)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryParkedOrder(qryParkedOrder);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询预埋撤单请求
    /// </summary>
    /// <param name="qryParkedOrderAction">查询预埋撤单字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryParkedOrderAction(QryParkedOrderActionField qryParkedOrderAction)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryParkedOrderAction(qryParkedOrderAction);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询交易通知请求
    /// </summary>
    /// <param name="qryTradingNotice">查询交易通知字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryTradingNotice(QryTradingNoticeField qryTradingNotice)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryTradingNotice(qryTradingNotice);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询经纪公司交易参数请求
    /// </summary>
    /// <param name="qryBrokerTradingParams">查询经纪公司交易参数字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryBrokerTradingParams(QryBrokerTradingParamsField qryBrokerTradingParams)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryBrokerTradingParams(qryBrokerTradingParams);
        }

        return NotLogined;
    }

    /// <summary>
    /// 查询经纪公司交易算法请求
    /// </summary>
    /// <param name="qryBrokerTradingAlgos">查询经纪公司交易算法字段信息</param>
    /// <returns>请求ID，小于0表示失败</returns>
    public int ReqQryBrokerTradingAlgos(QryBrokerTradingAlgosField qryBrokerTradingAlgos)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryBrokerTradingAlgos(qryBrokerTradingAlgos);
        }

        return NotLogined;
    }

    /// <summary>
    /// 投资者商品组SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommoditySPMMMargin"></param>
    /// <returns></returns>
    public int ReqQryInvestorCommoditySPMMMargin(QryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorCommoditySPMMMargin(qryInvestorCommoditySPMMMargin);
        }

        return NotLogined;
    }

    /// <summary>
    /// 投资者商品群SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommodityGroupSPMMMargin"></param>
    /// <returns></returns>
    public int ReqQryInvestorCommodityGroupSPMMMargin(QryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorCommodityGroupSPMMMargin(qryInvestorCommodityGroupSPMMMargin);
        }

        return NotLogined;
    }

    /// <summary>
    /// SPMM合约参数查询
    /// </summary>
    /// <param name="qrySPMMInstParam"></param>
    /// <returns></returns>
    public int ReqQrySPMMInstParam(QrySPMMInstParamField qrySPMMInstParam)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPMMInstParam(qrySPMMInstParam);
        }

        return NotLogined;
    }

    /// <summary>
    /// SPMM产品参数查询
    /// </summary>
    /// <param name="qrySPMMProductParam"></param>
    /// <returns></returns>
    public int ReqQrySPMMProductParam(QrySPMMProductParamField qrySPMMProductParam)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPMMProductParam(qrySPMMProductParam);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询SPBM附加跨品种抵扣参数
    /// </summary>
    /// <param name="qrySPBMAddOnInterParameter">查询SPBM附加跨品种抵扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQrySPBMAddOnInterParameter(QrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQrySPBMAddOnInterParameter(qrySPBMAddOnInterParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RCAMS组合产品信息
    /// </summary>
    /// <param name="qryRCAMSCombProductInfo">查询RCAMS组合产品信息</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSCombProductInfo(QryRCAMSCombProductInfoField qryRCAMSCombProductInfo)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRCAMSCombProductInfo(qryRCAMSCombProductInfo);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RCAMS合约参数
    /// </summary>
    /// <param name="qryRCAMSInstrParameter">查询RCAMS合约参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSInstrParameter(QryRCAMSInstrParameterField qryRCAMSInstrParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRCAMSInstrParameter(qryRCAMSInstrParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RCAMS品种内对锁仓折扣参数
    /// </summary>
    /// <param name="qryRCAMSIntraParameter">查询RCAMS品种内对锁仓折扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSIntraParameter(QryRCAMSIntraParameterField qryRCAMSIntraParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRCAMSIntraParameter(qryRCAMSIntraParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RCAMS跨品种抵扣参数
    /// </summary>
    /// <param name="qryRCAMSInterParameter">查询RCAMS跨品种抵扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSInterParameter(QryRCAMSInterParameterField qryRCAMSInterParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRCAMSInterParameter(qryRCAMSInterParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RCAMS空头期权调整参数
    /// </summary>
    /// <param name="qryRCAMSShortOptAdjustParam">查询RCAMS空头期权调整参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSShortOptAdjustParam(QryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRCAMSShortOptAdjustParam(qryRCAMSShortOptAdjustParam);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RCAMS投资者组合持仓
    /// </summary>
    /// <param name="qryRCAMSInvestorCombPosition">查询RCAMS投资者组合持仓</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSInvestorCombPosition(QryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRCAMSInvestorCombPosition(qryRCAMSInvestorCombPosition);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="qryInvestorProdRCAMSMargin">查询投资者品种/跨品种保证金</param>
    /// <returns>请求ID</returns>
    public int ReqQryInvestorProdRCAMSMargin(QryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorProdRCAMSMargin(qryInvestorProdRCAMSMargin);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RULE合约参数
    /// </summary>
    /// <param name="qryRULEInstrParameter">查询RULE合约参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRULEInstrParameter(QryRULEInstrParameterField qryRULEInstrParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRULEInstrParameter(qryRULEInstrParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RULE品种内对锁仓折扣参数
    /// </summary>
    /// <param name="qryRULEIntraParameter">查询RULE品种内对锁仓折扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRULEIntraParameter(QryRULEIntraParameterField qryRULEIntraParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRULEIntraParameter(qryRULEIntraParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询RULE跨品种抵扣参数
    /// </summary>
    /// <param name="qryRULEInterParameter">查询RULE跨品种抵扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRULEInterParameter(QryRULEInterParameterField qryRULEInterParameter)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryRULEInterParameter(qryRULEInterParameter);
        }

        return NotLogined;
    }

    /// <summary>
    /// 请求查询投资者产品RULE保证金
    /// </summary>
    /// <param name="qryInvestorProdRULEMargin">查询投资者产品RULE保证金</param>
    /// <returns>请求ID</returns>
    public int ReqQryInvestorProdRULEMargin(QryInvestorProdRULEMarginField qryInvestorProdRULEMargin)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorProdRULEMargin(qryInvestorProdRULEMargin);
        }

        return NotLogined;
    }

    /// <inheritdoc/>
    public int ReqQryInvestorPortfSetting(QryInvestorPortfSettingField qryInvestorPortfSetting)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorPortfSetting(qryInvestorPortfSetting);
        }

        return NotLogined;
    }

    /// <inheritdoc/>
    public int ReqQryInvestorInfoCommRec(QryInvestorInfoCommRecField qryInvestorInfoCommRec)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryInvestorInfoCommRec(qryInvestorInfoCommRec);
        }

        return NotLogined;
    }

    /// <inheritdoc/>
    public int ReqQryCombLeg(QryCombLegField qryCombLeg)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryCombLeg(qryCombLeg);
        }

        return NotLogined;
    }

    /// <inheritdoc/>
    public int ReqOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqOffsetSetting(inputOffsetSetting);
        }

        return NotLogined;
    }

    /// <inheritdoc/>
    public int ReqCancelOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqCancelOffsetSetting(inputOffsetSetting);
        }

        return NotLogined;
    }

    /// <inheritdoc/>
    public int ReqQryOffsetSetting(QryOffsetSettingField qryOffsetSetting)
    {
        if (_tradeClientCore.HasLogined())
        {
            return _tradeClientCore.ReqQryOffsetSetting(qryOffsetSetting);
        }

        return NotLogined;
    }
}