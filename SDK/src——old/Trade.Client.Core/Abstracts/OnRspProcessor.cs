using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using System.Runtime.CompilerServices;

namespace Trade.Client.Core.Abstracts;
internal abstract class OnRspProcessor<TTarget>(ClientContext context, string? message = null, VersionType versionType = VersionType.None)
    : Processor(context, message) where TTarget : class
{
    protected virtual void OnError(TTarget? field, RspInfoField rspInfo)
    {
    }

    protected virtual void OnNext(TTarget field)
    {
    }

    protected virtual object? OnComplete(TTarget? field)
    {
        return field;
    }

    protected virtual TTarget? GetTargetField<TSource>(TSource field) where TSource : struct
    {
        return field.Equals(default(TSource)) ? null : CreateInstance(field);
    }

    private TTarget? CreateInstance<TSource>(TSource field) where TSource : struct
    {
        return versionType switch
        {
            VersionType.None => (TTarget?)Activator.CreateInstance(typeof(TTarget), field),
            VersionType.Multiple => (TTarget?)Activator.CreateInstance(typeof(TTarget), _context.ClientSetting.TradeVersion, field),
            _ => throw new NotImplementedException(),
        };
    }

    protected void OnRspHandle<TSource>(TSource field, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast, [CallerMemberName] string memberName = "") where TSource : struct
    {
        var rspInfoField = new RspInfoField(rspInfo);

        var target = GetTargetField(field);

        if (rspInfoField.Fail())
        {
            _context.LogInformation("{message}响应失败:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}],RequestID[{RequestId}],IsLast[{IsLast}]",
                _message, rspInfoField.ErrorMsg, rspInfo.ErrorId, requestId, isLast);

            OnError(target, rspInfoField);

            _context.HandleCallBack(target, rspInfoField, memberName);

            return;
        }

        if (target != null)
        {
            OnNext(target);
        }

        if (isLast)
        {
            _context.LogInformation("{message}响应成功", _message);

            _context.HandleCallBack(OnComplete(target), memberName);
        }
    }
}
