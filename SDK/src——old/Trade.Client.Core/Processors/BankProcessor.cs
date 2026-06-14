using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Banks;

namespace Trade.Client.Core.Processors;

internal class BankProcessor(ClientContext context)
{
    private readonly FromBankToFutureByFutureProcessor _fromBankToFutureByFutureProcessor = new(context);
    private readonly FromFutureToBankByFutureProcessor _fromFutureToBankByFutureProcessor = new(context);
    private readonly QryAccountregisterProcessor _qryAccountregisterProcessor = new(context);
    private readonly QryContractBankProcessor _qryContractBankProcessor = new(context);
    private readonly QryTransferBankProcessor _qryTransferBankProcessor = new(context);
    private readonly QryTransferSerialProcessor _qryTransferSerialProcessor = new(context);
    private readonly QueryBankAccountMoneyByFutureProcessor _queryBankAccountMoneyByFutureProcessor = new(context);

    #region FromBankToFutureByFuture
    public int ReqFromBankToFutureByFuture(ReqTransferField reqTransfer)
    {
        return _fromBankToFutureByFutureProcessor.ReqFromBankToFutureByFuture(reqTransfer);
    }

    public void OnRspFromBankToFutureByFuture(CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _fromBankToFutureByFutureProcessor.OnRspFromBankToFutureByFuture(reqTransfer, rspInfo, requestId, isLast);
    }

    public void OnRtnFromBankToFutureByFuture(CThostFtdcRspTransferField rspTransfer)
    {
        _fromBankToFutureByFutureProcessor.OnRtnFromBankToFutureByFuture(rspTransfer);
    }

    public void OnErrRtnBankToFutureByFuture(CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期货发起银行资金转期货错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }
    #endregion

    #region FromFutureToBankByFuture
    public void OnRtnFromFutureToBankByFuture(CThostFtdcRspTransferField rspTransfer)
    {
        _fromFutureToBankByFutureProcessor.OnRtnFromFutureToBankByFuture(rspTransfer);
    }

    public void OnRspFromFutureToBankByFuture(CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _fromFutureToBankByFutureProcessor.OnRspFromFutureToBankByFuture(reqTransfer, rspInfo, requestId, isLast);
    }

    public int ReqFromFutureToBankByFuture(ReqTransferField reqTransfer)
    {
        return _fromFutureToBankByFutureProcessor.ReqFromFutureToBankByFuture(reqTransfer);
    }
    #endregion

    #region QryAccountregister
    public int ReqQryAccountregister(QryAccountregisterField qryAccountregister)
    {
        return _qryAccountregisterProcessor.ReqQryAccountregister(qryAccountregister);
    }

    public void OnRspQryAccountregister(CThostFtdcAccountregisterField accountregister, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryAccountregisterProcessor.OnRspQryAccountregister(accountregister, rspInfo, requestId, isLast);
    }
    #endregion

    #region QryContractBank
    public int ReqQryContractBank(QryContractBankField qryContractBank)
    {
        return _qryContractBankProcessor.ReqQryContractBank(qryContractBank);
    }

    public void OnRspQryContractBank(CThostFtdcContractBankField contractBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryContractBankProcessor.OnRspQryContractBank(contractBank, rspInfo, requestId, isLast);
    }
    #endregion

    #region QryTransferBank
    public int ReqQryTransferBank(QryTransferBankField qryTransferBank)
    {
        return _qryTransferBankProcessor.ReqQryTransferBank(qryTransferBank);
    }

    public void OnRspQryTransferBank(CThostFtdcTransferBankField transferBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryTransferBankProcessor.OnRspQryTransferBank(transferBank, rspInfo, requestId, isLast);
    }
    #endregion

    #region QryTransferSerial
    public int ReqQryTransferSerial(QryTransferSerialField qryTransferSerial)
    {
        return _qryTransferSerialProcessor.ReqQryTransferSerial(qryTransferSerial);
    }

    public void OnRspQryTransferSerial(CThostFtdcTransferSerialField transferSerial, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryTransferSerialProcessor.OnRspQryTransferSerial(transferSerial, rspInfo, requestId, isLast);
    }
    #endregion

    #region QueryBankAccountMoneyByFuture
    public void OnRtnQueryBankBalanceByFuture(CThostFtdcNotifyQueryAccountField notifyQueryAccount)
    {
        _queryBankAccountMoneyByFutureProcessor.OnRtnQueryBankBalanceByFuture(notifyQueryAccount);
    }

    public void OnRspQueryBankAccountMoneyByFuture(CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryBankAccountMoneyByFutureProcessor.OnRspQueryBankAccountMoneyByFuture(reqQueryAccount, rspInfo, requestId, isLast);
    }

    public int ReqQueryBankAccountMoneyByFuture(ReqQueryAccountField reqQueryAccount)
    {
        return _queryBankAccountMoneyByFutureProcessor.ReqQueryBankAccountMoneyByFuture(reqQueryAccount);
    }
    #endregion

    public void OnRtnFromBankToFutureByBank(CThostFtdcRspTransferField rspTransfer)
    {
        context.LogInformation("银行发起银行资金转期货通知：{TradeAmount},{BankAccount}",
             rspTransfer.TradeAmount, rspTransfer.BankAccount);
    }

    public void OnRtnFromFutureToBankByBank(CThostFtdcRspTransferField rspTransfer)
    {
        context.LogInformation("银行发起期货资金转银行通知：{TradeAmount},{BankAccount}",
             rspTransfer.TradeAmount, rspTransfer.BankAccount);
    }

    public void OnRtnRepealFromBankToFutureByBank(CThostFtdcRspRepealField rspRepeal)
    {
        context.LogInformation("银行发起冲正银行转期货通知：{BankAccount}",
             rspRepeal.BankAccount);
    }

    public void OnRtnRepealFromFutureToBankByBank(CThostFtdcRspRepealField rspRepeal)
    {
        context.LogInformation("银行发起冲正期货转银行通知：{BankAccount}",
             rspRepeal.BankAccount);
    }

    public void OnRtnRepealFromBankToFutureByFutureManual(CThostFtdcRspRepealField rspRepeal)
    {
        context.LogInformation("期货发起冲正银行转期货通知：{BankAccount}",
             rspRepeal.BankAccount);
    }

    public void OnRtnRepealFromFutureToBankByFutureManual(CThostFtdcRspRepealField rspRepeal)
    {
        context.LogInformation("期货发起冲正期货转银行通知：{BankAccount}",
             rspRepeal.BankAccount);
    }

    public void OnErrRtnFutureToBankByFuture(CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期货发起期货资金转银行错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnErrRtnRepealBankToFutureByFutureManual(CThostFtdcReqRepealField reqRepeal, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期货发起冲正银行转期货错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnErrRtnRepealFutureToBankByFutureManual(CThostFtdcReqRepealField reqRepeal, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期货发起冲正期货转银行错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnErrRtnQueryBankBalanceByFuture(CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        context.LogInformation("期货发起查询银行余额错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }

    public void OnRtnRepealFromFutureToBankByFuture(CThostFtdcRspRepealField rspRepeal)
    {
        context.LogInformation("系统发起冲正期货转银行通知：{BankAccount}",
             rspRepeal.BankAccount);
    }

    public void OnRtnRepealFromBankToFutureByFuture(CThostFtdcRspRepealField rspRepeal)
    {
        context.LogInformation("系统发起冲正银行转期货通知：{BankAccount}",
             rspRepeal.BankAccount);
    }

    public void OnRtnOpenAccountByBank(CThostFtdcOpenAccountField openAccount)
    {
        context.LogInformation("银行发起开户通知：{BankAccount}",
            openAccount.BankAccount);
    }

    public void OnRtnCancelAccountByBank(CThostFtdcCancelAccountField cancelAccount)
    {
        context.LogInformation("银行发起销户通知：{BankAccount}",
             cancelAccount.BankAccount);
    }

    public void OnRtnChangeAccountByBank(CThostFtdcChangeAccountField changeAccount)
    {
        context.LogInformation("银行发起变更银行账号通知：{BankAccount},{NewBankAccount}",
             changeAccount.BankAccount, changeAccount.NewBankAccount);
    }
}