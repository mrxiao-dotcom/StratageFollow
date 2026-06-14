using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Accounts;

namespace Trade.Client.Core.Processors;

internal class AccountProcessor(ClientContext context)
{
    private readonly UserPasswordUpdateProcessor _userPasswordUpdateProcessor = new(context);
    private readonly TradingAccountPasswordUpdateProcessor _tradingAccountPasswordUpdateProcessor = new(context);
    private readonly QryTradingAccountProcessor _qryTradingAccountProcessor = new(context);
    private readonly QryInvestorProcessor _qryInvestorProcessor = new(context);
    private readonly QrySecAgentTradingAccountProcessor _qrySecAgentTradingAccountProcessor = new(context);

    public int ReqUserPasswordUpdate(UserPasswordUpdateField userPasswordUpdate)
    {
        return _userPasswordUpdateProcessor.ReqUserPasswordUpdate(userPasswordUpdate);
    }

    public void OnRspUserPasswordUpdate(CThostFtdcUserPasswordUpdateField userPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _userPasswordUpdateProcessor.OnRspUserPasswordUpdate(userPasswordUpdate, rspInfo, requestId, isLast);
    }

    public int ReqTradingAccountPasswordUpdate(TradingAccountPasswordUpdateField tradingAccountPasswordUpdate)
    {
        return _tradingAccountPasswordUpdateProcessor.ReqTradingAccountPasswordUpdate(tradingAccountPasswordUpdate);
    }

    public void OnRspTradingAccountPasswordUpdate(CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _tradingAccountPasswordUpdateProcessor.OnRspTradingAccountPasswordUpdate(tradingAccountPasswordUpdate, rspInfo, requestId, isLast);
    }

    public int ReqQryTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        return _qryTradingAccountProcessor.ReqQryTradingAccount(qryTradingAccount);
    }

    public void OnRspQryTradingAccount(CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryTradingAccountProcessor.OnRspQryTradingAccount(tradingAccount, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestor(QryInvestorField qryInvestor)
    {
        return _qryInvestorProcessor.ReqQryInvestor(qryInvestor);
    }

    public void OnRspQryInvestor(CThostFtdcInvestorField investor, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorProcessor.OnRspQryInvestor(investor, rspInfo, requestId, isLast);
    }

    public int ReqQrySecAgentTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        return _qrySecAgentTradingAccountProcessor.ReqQrySecAgentTradingAccount(qryTradingAccount);
    }

    public void OnRspQrySecAgentTradingAccount(CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySecAgentTradingAccountProcessor.OnRspQrySecAgentTradingAccount(tradingAccount, rspInfo, requestId, isLast);
    }
}
