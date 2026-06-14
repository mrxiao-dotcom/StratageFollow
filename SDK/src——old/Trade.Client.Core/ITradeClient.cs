using Ctp.Sdk.Data.Fields;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core;
/// <summary>
/// 交易接口封装成一个Client
/// </summary>
public interface ITradeClient
{
    /// <summary>
    /// 客户端的上下文
    /// </summary>
    IClientContext ClientContext { get; }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    string GetApiVersion();

    /// <summary>
    /// 获取已连接的前置的信息
    /// </summary>
    /// <returns></returns>
    FrontInfoField GetFrontInfo();

    /// <summary>
    /// 初始化API实例并连接CTP登录
    /// </summary>
    void Start();

    /// <summary>
    /// 退出登录CTP，并销毁API实例
    /// </summary>
    void Stop();

    /// <summary>
    /// 用户口令更新请求
    /// </summary>
    /// <param name="userPasswordUpdate"></param>
    /// <returns></returns>
    int ReqUserPasswordUpdate(UserPasswordUpdateField userPasswordUpdate);

    /// <summary>
    /// 资金账户口令更新请求
    /// </summary>
    /// <param name="tradingAccountPasswordUpdate"></param>
    /// <returns></returns>
    int ReqTradingAccountPasswordUpdate(TradingAccountPasswordUpdateField tradingAccountPasswordUpdate);

    /// <summary>
    /// 查询用户当前支持的认证模式
    /// </summary>
    /// <param name="reqUserAuthMethod"></param>
    /// <returns></returns>
    int ReqUserAuthMethod(ReqUserAuthMethodField reqUserAuthMethod);

    /// <summary>
    /// 用户发出获取图形验证码请求
    /// </summary>
    /// <param name="reqGenUserCaptcha"></param>
    /// <returns></returns>
    int ReqGenUserCaptcha(ReqGenUserCaptchaField reqGenUserCaptcha);

    /// <summary>
    /// 用户发出获取短信验证码请求
    /// </summary>
    /// <param name="reqGenUserText"></param>
    /// <returns></returns>
    int ReqGenUserText(ReqGenUserTextField reqGenUserText);

    /// <summary>
    /// 用户发出带有图片验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithCaptcha"></param>
    /// <returns></returns>
    int ReqUserLoginWithCaptcha(ReqUserLoginWithCaptchaField reqUserLoginWithCaptcha);

    /// <summary>
    /// 用户发出带有短信验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithText"></param>
    /// <returns></returns>
    int ReqUserLoginWithText(ReqUserLoginWithTextField reqUserLoginWithText);

    /// <summary>
    /// 用户发出带有动态口令的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithOTP"></param>
    /// <returns></returns>
    int ReqUserLoginWithOTP(ReqUserLoginWithOTPField reqUserLoginWithOTP);

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="userLogout"></param>
    /// <returns></returns>
    int ReqUserLogout(UserLogoutField userLogout);

    /// <summary>
    /// 报单录入请求
    /// </summary>
    /// <param name="inputOrder"></param>
    /// <returns></returns>
    int ReqOrderInsert(InputOrderField inputOrder);

    /// <summary>
    /// 预埋单录入请求
    /// </summary>
    /// <param name="parkedOrder"></param>
    /// <returns></returns>
    int ReqParkedOrderInsert(ParkedOrderField parkedOrder);

    /// <summary>
    /// 预埋撤单录入请求
    /// </summary>
    /// <param name="parkedOrderAction"></param>
    /// <returns></returns>
    int ReqParkedOrderAction(ParkedOrderActionField parkedOrderAction);

    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="inputOrderAction"></param>
    /// <returns></returns>
    int ReqOrderAction(InputOrderActionField inputOrderAction);

    /// <summary>
    /// 查询最大报单数量请求
    /// </summary>
    /// <param name="qryMaxOrderVolume"></param>
    /// <returns></returns>
    int ReqQryMaxOrderVolume(QryMaxOrderVolumeField qryMaxOrderVolume);

    /// <summary>
    /// 投资者结算结果确认
    /// </summary>
    /// <param name="pSettlementInfoConfirm"></param>
    /// <returns></returns>
    int ReqSettlementInfoConfirm(SettlementInfoConfirmField pSettlementInfoConfirm);

    /// <summary>
    /// 请求删除预埋单
    /// </summary>
    /// <param name="removeParkedOrder"></param>
    /// <returns></returns>
    int ReqRemoveParkedOrder(RemoveParkedOrderField removeParkedOrder);

    /// <summary>
    /// 请求删除预埋撤单
    /// </summary>
    /// <param name="removeParkedOrderAction"></param>
    /// <returns></returns>
    int ReqRemoveParkedOrderAction(RemoveParkedOrderActionField removeParkedOrderAction);

    /// <summary>
    /// 执行宣告录入请求
    /// </summary>
    /// <param name="inputExecOrder"></param>
    /// <returns></returns>
    int ReqExecOrderInsert(InputExecOrderField inputExecOrder);

    /// <summary>
    /// 执行宣告操作请求
    /// </summary>
    /// <param name="inputExecOrderAction"></param>
    /// <returns></returns>
    int ReqExecOrderAction(InputExecOrderActionField inputExecOrderAction);

    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="inputForQuote"></param>
    /// <returns></returns>
    int ReqForQuoteInsert(InputForQuoteField inputForQuote);

    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="inputQuote"></param>
    /// <returns></returns>
    int ReqQuoteInsert(InputQuoteField inputQuote);

    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="inputQuoteAction"></param>
    /// <returns></returns>
    int ReqQuoteAction(InputQuoteActionField inputQuoteAction);

    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="inputBatchOrderAction"></param>
    /// <returns></returns>
    int ReqBatchOrderAction(InputBatchOrderActionField inputBatchOrderAction);

    /// <summary>
    /// 期权自对冲录入请求
    /// </summary>
    /// <param name="inputOptionSelfClose"></param>
    /// <returns></returns>
    int ReqOptionSelfCloseInsert(InputOptionSelfCloseField inputOptionSelfClose);

    /// <summary>
    /// 期权自对冲操作请求
    /// </summary>
    /// <param name="inputOptionSelfCloseAction"></param>
    /// <returns></returns>
    int ReqOptionSelfCloseAction(InputOptionSelfCloseActionField inputOptionSelfCloseAction);

    /// <summary>
    /// 申请组合录入请求
    /// </summary>
    /// <param name="inputCombAction"></param>
    /// <returns></returns>
    int ReqCombActionInsert(InputCombActionField inputCombAction);

    /// <summary>
    /// 请求查询报单
    /// </summary>
    /// <param name="qryOrder"></param>
    /// <returns></returns>
    int ReqQryOrder(QryOrderField qryOrder);

    /// <summary>
    /// 请求查询成交
    /// </summary>
    /// <param name="qryTrade"></param>
    /// <returns></returns>
    int ReqQryTrade(QryTradeField qryTrade);

    /// <summary>
    /// 请求查询投资者持仓
    /// </summary>
    /// <param name="qryInvestorPosition"></param>
    /// <returns></returns>
    int ReqQryInvestorPosition(QryInvestorPositionField qryInvestorPosition);

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <returns></returns>
    int ReqQryTradingAccount(QryTradingAccountField qryTradingAccount);

    /// <summary>
    /// 请求查询投资者
    /// </summary>
    /// <param name="qryInvestor"></param>
    /// <returns></returns>
    int ReqQryInvestor(QryInvestorField qryInvestor);

    /// <summary>
    /// 请求查询交易编码
    /// </summary>
    /// <param name="qryTradingCode"></param>
    /// <returns></returns>
    int ReqQryTradingCode(QryTradingCodeField qryTradingCode);

    /// <summary>
    /// 请求查询合约保证金率
    /// </summary>
    /// <param name="qryInstrumentMarginRate"></param>
    /// <returns></returns>
    int ReqQryInstrumentMarginRate(QryInstrumentMarginRateField qryInstrumentMarginRate);

    /// <summary>
    /// 请求查询合约手续费率
    /// </summary>
    /// <param name="qryInstrumentCommissionRate"></param>
    /// <returns></returns>
    int ReqQryInstrumentCommissionRate(QryInstrumentCommissionRateField qryInstrumentCommissionRate);

    /// <summary>
    /// 请求查询交易所
    /// </summary>
    /// <param name="qryExchange"></param>
    /// <returns></returns>
    int ReqQryExchange(QryExchangeField qryExchange);

    /// <summary>
    /// 请求查询产品
    /// </summary>
    /// <param name="qryProduct"></param>
    /// <returns></returns>
    int ReqQryProduct(QryProductField qryProduct);

    /// <summary>
    /// 请求查询合约
    /// </summary>
    /// <param name="qryInstrument"></param>
    /// <returns></returns>
    int ReqQryInstrument(QryInstrumentField qryInstrument);

    /// <summary>
    /// 请求查询行情
    /// </summary>
    /// <param name="qryDepthMarketData"></param>
    /// <returns></returns>
    int ReqQryDepthMarketData(QryDepthMarketDataField qryDepthMarketData);

    /// <summary>
    /// 请求查询投资者结算结果
    /// </summary>
    /// <param name="qrySettlementInfo"></param>
    /// <returns></returns>
    int ReqQrySettlementInfo(QrySettlementInfoField qrySettlementInfo);

    /// <summary>
    /// 请求查询转帐银行
    /// </summary>
    /// <param name="qryTransferBank"></param>
    /// <returns></returns>
    int ReqQryTransferBank(QryTransferBankField qryTransferBank);

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionDetail"></param>
    /// <returns></returns>
    int ReqQryInvestorPositionDetail(QryInvestorPositionDetailField qryInvestorPositionDetail);

    /// <summary>
    /// 请求查询客户通知
    /// </summary>
    /// <param name="qryNotice"></param>
    /// <returns></returns>
    int ReqQryNotice(QryNoticeField qryNotice);

    /// <summary>
    /// 请求查询结算信息确认
    /// </summary>
    /// <param name="qrySettlementInfoConfirm"></param>
    /// <returns></returns>
    int ReqQrySettlementInfoConfirm(QrySettlementInfoConfirmField qrySettlementInfoConfirm);

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionCombineDetail"></param>
    /// <returns></returns>
    int ReqQryInvestorPositionCombineDetail(QryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail);

    /// <summary>
    /// 请求查询保证金监管系统经纪公司资金账户密钥
    /// </summary>
    /// <param name="qryCFMMCTradingAccountKey"></param>
    /// <returns></returns>
    int ReqQryCFMMCTradingAccountKey(QryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey);

    /// <summary>
    /// 请求查询仓单折抵信息
    /// </summary>
    /// <param name="qryEWarrantOffset"></param>
    /// <returns></returns>
    int ReqQryEWarrantOffset(QryEWarrantOffsetField qryEWarrantOffset);

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="qryInvestorProductGroupMargin"></param>
    /// <returns></returns>
    int ReqQryInvestorProductGroupMargin(QryInvestorProductGroupMarginField qryInvestorProductGroupMargin);

    /// <summary>
    /// 请求查询交易所保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRate"></param>
    /// <returns></returns>
    int ReqQryExchangeMarginRate(QryExchangeMarginRateField qryExchangeMarginRate);

    /// <summary>
    /// 请求查询交易所调整保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRateAdjust"></param>
    /// <returns></returns>
    int ReqQryExchangeMarginRateAdjust(QryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust);

    /// <summary>
    /// 请求查询汇率
    /// </summary>
    /// <param name="qryExchangeRate"></param>
    /// <returns></returns>
    int ReqQryExchangeRate(QryExchangeRateField qryExchangeRate);

    /// <summary>
    /// 请求查询二级代理操作员银期权限
    /// </summary>
    /// <param name="qrySecAgentACIdMap"></param>
    /// <returns></returns>
    int ReqQrySecAgentACIdMap(QrySecAgentACIdMapField qrySecAgentACIdMap);

    /// <summary>
    /// 请求查询产品报价汇率
    /// </summary>
    /// <param name="qryProductExchRate"></param>
    /// <returns></returns>
    int ReqQryProductExchRate(QryProductExchRateField qryProductExchRate);

    /// <summary>
    /// 请求查询产品组
    /// </summary>
    /// <param name="qryProductGroup"></param>
    /// <returns></returns>
    int ReqQryProductGroup(QryProductGroupField qryProductGroup);

    /// <summary>
    /// 请求查询做市商合约手续费率
    /// </summary>
    /// <param name="qryMMInstrumentCommissionRate"></param>
    /// <returns></returns>
    int ReqQryMMInstrumentCommissionRate(QryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate);

    /// <summary>
    /// 请求查询做市商期权合约手续费
    /// </summary>
    /// <param name="qryMMOptionInstrCommRate"></param>
    /// <returns></returns>
    int ReqQryMMOptionInstrCommRate(QryMMOptionInstrCommRateField qryMMOptionInstrCommRate);

    /// <summary>
    /// 请求查询报单手续费
    /// </summary>
    /// <param name="qryInstrumentOrderCommRate"></param>
    /// <returns></returns>
    int ReqQryInstrumentOrderCommRate(QryInstrumentOrderCommRateField qryInstrumentOrderCommRate);

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <returns></returns>
    int ReqQrySecAgentTradingAccount(QryTradingAccountField qryTradingAccount);

    /// <summary>
    /// 请求查询二级代理商资金校验模式
    /// </summary>
    /// <param name="qrySecAgentCheckMode"></param>
    /// <returns></returns>
    int ReqQrySecAgentCheckMode(QrySecAgentCheckModeField qrySecAgentCheckMode);

    /// <summary>
    /// 请求查询二级代理商信息
    /// </summary>
    /// <param name="qrySecAgentTradeInfo"></param>
    /// <returns></returns>
    int ReqQrySecAgentTradeInfo(QrySecAgentTradeInfoField qrySecAgentTradeInfo);

    /// <summary>
    /// 请求查询期权交易成本
    /// </summary>
    /// <param name="qryOptionInstrTradeCost"></param>
    /// <returns></returns>
    int ReqQryOptionInstrTradeCost(QryOptionInstrTradeCostField qryOptionInstrTradeCost);

    /// <summary>
    /// 请求查询期权合约手续费
    /// </summary>
    /// <param name="qryOptionInstrCommRate"></param>
    /// <returns></returns>
    int ReqQryOptionInstrCommRate(QryOptionInstrCommRateField qryOptionInstrCommRate);

    /// <summary>
    /// 请求查询执行宣告
    /// </summary>
    /// <param name="qryExecOrder"></param>
    /// <returns></returns>
    int ReqQryExecOrder(QryExecOrderField qryExecOrder);

    /// <summary>
    /// 请求查询询价
    /// </summary>
    /// <param name="qryForQuote"></param>
    /// <returns></returns>
    int ReqQryForQuote(QryForQuoteField qryForQuote);

    /// <summary>
    /// 请求查询报价
    /// </summary>
    /// <param name="qryQuote"></param>
    /// <returns></returns>
    int ReqQryQuote(QryQuoteField qryQuote);

    /// <summary>
    /// 请求查询期权自对冲
    /// </summary>
    /// <param name="qryOptionSelfClose"></param>
    /// <returns></returns>
    int ReqQryOptionSelfClose(QryOptionSelfCloseField qryOptionSelfClose);

    /// <summary>
    /// 请求查询投资单元
    /// </summary>
    /// <param name="qryInvestUnit"></param>
    /// <returns></returns>
    int ReqQryInvestUnit(QryInvestUnitField qryInvestUnit);

    /// <summary>
    /// 请求查询组合合约安全系数
    /// </summary>
    /// <param name="qryCombInstrumentGuard"></param>
    /// <returns></returns>
    int ReqQryCombInstrumentGuard(QryCombInstrumentGuardField qryCombInstrumentGuard);

    /// <summary>
    /// 请求查询申请组合
    /// </summary>
    /// <param name="qryCombAction"></param>
    /// <returns></returns>
    int ReqQryCombAction(QryCombActionField qryCombAction);

    /// <summary>
    /// 请求查询转帐流水
    /// </summary>
    /// <param name="qryTransferSerial"></param>
    /// <returns></returns>
    int ReqQryTransferSerial(QryTransferSerialField qryTransferSerial);

    /// <summary>
    /// 请求查询银期签约关系
    /// </summary>
    /// <param name="qryAccountregister"></param>
    /// <returns></returns>
    int ReqQryAccountregister(QryAccountregisterField qryAccountregister);

    /// <summary>
    /// 请求查询签约银行
    /// </summary>
    /// <param name="qryContractBank"></param>
    /// <returns></returns>
    int ReqQryContractBank(QryContractBankField qryContractBank);

    /// <summary>
    /// 请求查询预埋单
    /// </summary>
    /// <param name="qryParkedOrder"></param>
    /// <returns></returns>
    int ReqQryParkedOrder(QryParkedOrderField qryParkedOrder);

    /// <summary>
    /// 请求查询预埋撤单
    /// </summary>
    /// <param name="qryParkedOrderAction"></param>
    /// <returns></returns>
    int ReqQryParkedOrderAction(QryParkedOrderActionField qryParkedOrderAction);

    /// <summary>
    /// 请求查询交易通知
    /// </summary>
    /// <param name="qryTradingNotice"></param>
    /// <returns></returns>
    int ReqQryTradingNotice(QryTradingNoticeField qryTradingNotice);

    /// <summary>
    /// 请求查询经纪公司交易参数
    /// </summary>
    /// <param name="qryBrokerTradingParams"></param>
    /// <returns></returns>
    int ReqQryBrokerTradingParams(QryBrokerTradingParamsField qryBrokerTradingParams);

    /// <summary>
    /// 请求查询经纪公司交易算法
    /// </summary>
    /// <param name="qryBrokerTradingAlgos"></param>
    /// <returns></returns>
    int ReqQryBrokerTradingAlgos(QryBrokerTradingAlgosField qryBrokerTradingAlgos);

    /// <summary>
    /// 请求查询监控中心用户令牌
    /// </summary>
    /// <param name="queryCFMMCTradingAccountToken"></param>
    /// <returns></returns>
    int ReqQueryCFMMCTradingAccountToken(QueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken);

    /// <summary>
    /// 期货发起银行资金转期货请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <returns></returns>
    int ReqFromBankToFutureByFuture(ReqTransferField reqTransfer);

    /// <summary>
    /// 期货发起期货资金转银行请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <returns></returns>
    int ReqFromFutureToBankByFuture(ReqTransferField reqTransfer);

    /// <summary>
    /// 期货发起查询银行余额请求
    /// </summary>
    /// <param name="reqQueryAccount"></param>
    /// <returns></returns>
    int ReqQueryBankAccountMoneyByFuture(ReqQueryAccountField reqQueryAccount);

    /// <summary>
    /// 请求组合优惠比例
    /// </summary>
    /// <param name="qryCombPromotionParam"></param>
    /// <returns></returns>
    int ReqQryCombPromotionParam(QryCombPromotionParamField qryCombPromotionParam);

    /// <summary>
    /// 请求查询分类合约
    /// </summary>
    /// <param name="qryClassifiedInstrument"></param>
    /// <returns></returns>
    int ReqQryClassifiedInstrument(QryClassifiedInstrumentField qryClassifiedInstrument);

    /// <summary>
    /// 投资者风险结算持仓查询
    /// </summary>
    /// <param name="qryRiskSettleInvstPosition"></param>
    /// <returns></returns>
    int ReqQryRiskSettleInvstPosition(QryRiskSettleInvstPositionField qryRiskSettleInvstPosition);

    /// <summary>
    /// 风险结算产品查询
    /// </summary>
    /// <param name="qryRiskSettleProductStatus"></param>
    /// <returns></returns>
    int ReqQryRiskSettleProductStatus(QryRiskSettleProductStatusField qryRiskSettleProductStatus);

    /// <summary>
    /// SPBM期货合约参数查询
    /// </summary>
    /// <param name="qrySPBMFutureParameter"></param>
    /// <returns></returns>
	int ReqQrySPBMFutureParameter(QrySPBMFutureParameterField qrySPBMFutureParameter);

    /// <summary>
    /// SPBM期权合约参数查询
    /// </summary>
    /// <param name="qrySPBMOptionParameter"></param>
    /// <returns></returns>
    int ReqQrySPBMOptionParameter(QrySPBMOptionParameterField qrySPBMOptionParameter);

    /// <summary>
    /// SPBM品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="qrySPBMIntraParameter"></param>
    /// <returns></returns>
    int ReqQrySPBMIntraParameter(QrySPBMIntraParameterField qrySPBMIntraParameter);

    /// <summary>
    /// SPBM跨品种抵扣参数查询
    /// </summary>
    /// <param name="qrySPBMInterParameter"></param>
    /// <returns></returns>
    int ReqQrySPBMInterParameter(QrySPBMInterParameterField qrySPBMInterParameter);

    /// <summary>
    /// SPBM组合保证金套餐查询
    /// </summary>
    /// <param name="qrySPBMPortfDefinition"></param>
    /// <returns></returns>
    int ReqQrySPBMPortfDefinition(QrySPBMPortfDefinitionField qrySPBMPortfDefinition);

    /// <summary>
    /// 投资者SPBM套餐选择查询
    /// </summary>
    /// <param name="qrySPBMInvestorPortfDef"></param>
    /// <returns></returns>
    int ReqQrySPBMInvestorPortfDef(QrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef);

    /// <summary>
    /// 投资者新型组合保证金系数查询
    /// </summary>
    /// <param name="qryInvestorPortfMarginRatio"></param>
    /// <returns></returns>
    int ReqQryInvestorPortfMarginRatio(QryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio);

    /// <summary>
    /// 投资者产品SPBM明细查询
    /// </summary>
    /// <param name="qryInvestorProdSPBMDetail"></param>
    /// <returns></returns>
    int ReqQryInvestorProdSPBMDetail(QryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail);

    /// <summary>
    /// 投资者商品组SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommoditySPMMMargin"></param>
    /// <returns></returns>
    int ReqQryInvestorCommoditySPMMMargin(QryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin);

    /// <summary>
    /// 投资者商品群SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommodityGroupSPMMMargin"></param>
    /// <returns></returns>
    int ReqQryInvestorCommodityGroupSPMMMargin(QryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin);

    /// <summary>
    /// SPMM合约参数查询
    /// </summary>
    /// <param name="qrySPMMInstParam"></param>
    /// <returns></returns>
    int ReqQrySPMMInstParam(QrySPMMInstParamField qrySPMMInstParam);

    /// <summary>
    /// SPMM产品参数查询
    /// </summary>
    /// <param name="qrySPMMProductParam"></param>
    /// <returns></returns>
    int ReqQrySPMMProductParam(QrySPMMProductParamField qrySPMMProductParam);

    /// <summary>
    /// SPBM附加跨品种抵扣参数查询
    /// </summary>
    /// <param name="qrySPBMAddOnInterParameter"></param>
    /// <returns></returns>
    int ReqQrySPBMAddOnInterParameter(QrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter);

    /// <summary>
    /// RCAMS产品组合信息查询
    /// </summary>
    /// <param name="qryRCAMSCombProductInfo"></param>
    /// <returns></returns>
    int ReqQryRCAMSCombProductInfo(QryRCAMSCombProductInfoField qryRCAMSCombProductInfo);

    /// <summary>
    /// RCAMS同合约风险对冲参数查询
    /// </summary>
    /// <param name="qryRCAMSInstrParameter"></param>
    /// <returns></returns>
    int ReqQryRCAMSInstrParameter(QryRCAMSInstrParameterField qryRCAMSInstrParameter);

    /// <summary>
    /// RCAMS品种内风险对冲参数查询
    /// </summary>
    /// <param name="qryRCAMSIntraParameter"></param>
    /// <returns></returns>
    int ReqQryRCAMSIntraParameter(QryRCAMSIntraParameterField qryRCAMSIntraParameter);

    /// <summary>
    /// RCAMS跨品种风险折抵参数查询
    /// </summary>
    /// <param name="qryRCAMSInterParameter"></param>
    /// <returns></returns>
    int ReqQryRCAMSInterParameter(QryRCAMSInterParameterField qryRCAMSInterParameter);

    /// <summary>
    /// RCAMS空头期权风险调整参数查询
    /// </summary>
    /// <param name="qryRCAMSShortOptAdjustParam"></param>
    /// <returns></returns>
    int ReqQryRCAMSShortOptAdjustParam(QryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam);

    /// <summary>
    /// RCAMS策略组合持仓查询
    /// </summary>
    /// <param name="qryRCAMSInvestorCombPosition"></param>
    /// <returns></returns>
    int ReqQryRCAMSInvestorCombPosition(QryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition);

    /// <summary>
    /// 投资者品种RCAMS保证金查询
    /// </summary>
    /// <param name="qryInvestorProdRCAMSMargin"></param>
    /// <returns></returns>
    int ReqQryInvestorProdRCAMSMargin(QryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin);

    /// <summary>
    /// RULE合约保证金参数查询
    /// </summary>
    /// <param name="qryRULEInstrParameter"></param>
    /// <returns></returns>
    int ReqQryRULEInstrParameter(QryRULEInstrParameterField qryRULEInstrParameter);

    /// <summary>
    /// RULE品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="qryRULEIntraParameter"></param>
    /// <returns></returns>
    int ReqQryRULEIntraParameter(QryRULEIntraParameterField qryRULEIntraParameter);

    /// <summary>
    /// RULE跨品种抵扣参数查询
    /// </summary>
    /// <param name="qryRULEInterParameter"></param>
    /// <returns></returns>
    int ReqQryRULEInterParameter(QryRULEInterParameterField qryRULEInterParameter);

    /// <summary>
    /// 投资者产品RULE保证金查询
    /// </summary>
    /// <param name="qryInvestorProdRULEMargin"></param>
    /// <returns></returns>
    int ReqQryInvestorProdRULEMargin(QryInvestorProdRULEMarginField qryInvestorProdRULEMargin);

    /// <summary>
    /// 投资者新型组合保证金开关查询
    /// </summary>
    /// <param name="qryInvestorPortfSetting"></param>
    /// <returns></returns>
    int ReqQryInvestorPortfSetting(QryInvestorPortfSettingField qryInvestorPortfSetting);

    /// <summary>
    /// 投资者申报费阶梯收取记录查询
    /// </summary>
    /// <param name="qryInvestorInfoCommRec"></param>
    /// <returns></returns>
    int ReqQryInvestorInfoCommRec(QryInvestorInfoCommRecField qryInvestorInfoCommRec);

    /// <summary>
    /// 组合腿信息查询
    /// </summary>
    /// <param name="qryCombLeg"></param>
    /// <returns></returns>
    int ReqQryCombLeg(QryCombLegField qryCombLeg);

    /// <summary>
    /// 对冲设置请求
    /// </summary>
    /// <param name="inputOffsetSetting"></param>
    /// <returns></returns>
    int ReqOffsetSetting(InputOffsetSettingField inputOffsetSetting);

    /// <summary>
    /// 对冲设置撤销请求
    /// </summary>
    /// <param name="inputOffsetSetting"></param>
    /// <returns></returns>
    int ReqCancelOffsetSetting(InputOffsetSettingField inputOffsetSetting);

    /// <summary>
    /// 投资者对冲设置查询
    /// </summary>
    /// <param name="qryOffsetSetting"></param>
    /// <returns></returns>
    int ReqQryOffsetSetting(QryOffsetSettingField qryOffsetSetting);
}
