using Ctp.Sdk.Trade;

namespace Trade.Client.Core.Abstracts;
internal abstract class Processor(ClientContext context, string? message = null)
{
    protected readonly ClientContext _context = context;
    protected readonly string? _message = message;

    protected string GetBrokerId(string brokerId)
    {
        if (string.IsNullOrEmpty(brokerId))
        {
            return _context.ClientSetting.BrokerId;
        }

        return brokerId;
    }

    protected string GetUserId(string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return _context.ClientSetting.UserId;
        }

        return userId;
    }

    protected int FireRequest(Func<ITradeApi, int, int> func)
    {
        var i = func.Invoke(_context.TradeApi, _context.GetRequestId());

        _context.LogInformation("{message}:{I}", _message ?? func.Method.Name, i);

        return i;
    }

    protected int FireQryRequest(Func<ITradeApi, int, int> func, string? parameter = null)
    {
        _context.TradeQuery.TryAdd(new(func.Method.Name + parameter, () =>
        {
            var i = func.Invoke(_context.TradeApi, _context.GetRequestId());

            _context.LogInformation("{message}:{I}", _message ?? func.Method.Name, i);
        }));

        return 0;
    }
}
