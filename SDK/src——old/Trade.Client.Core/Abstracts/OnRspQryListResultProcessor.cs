namespace Trade.Client.Core.Abstracts;
internal abstract class OnRspQryListResultProcessor<TTarget>(ClientContext context, string? message = null, VersionType versionType = VersionType.None) :
    OnRspProcessor<TTarget>(context, message, versionType) where TTarget : class
{
    private readonly List<TTarget> _results = [];

    protected override void OnNext(TTarget field)
    {
        _results.Add(field);
    }

    protected override object? OnComplete(TTarget? field)
    {
        var list = new List<TTarget>(_results);

        _results.Clear();

        return OnComplete(list);
    }

    protected virtual object? OnComplete(List<TTarget> list)
    {
        return list;
    }
}
