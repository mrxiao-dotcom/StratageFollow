using System.Collections.Concurrent;

namespace Trade.Client.Core.Abstracts;
/// <summary>
/// 查询接口的存储信息
/// </summary>
/// <param name="Name"></param>
/// <param name="Action"></param>
public record QueryInfo(string Name, Action Action);

/// <summary>
/// 执行查询的队列
/// </summary>
public class TradeQuery : ConcurrentDictionary<string, QueryInfo>, IDisposable
{
    private readonly ConcurrentQueue<string> _queries = new();

    private bool _waiting = false;
    private bool _isRuning = false;
    private DateTime _lastResponseTime = DateTime.Now;
    private int _timeoutMs = 5000;

    private Thread? _thread;

    /// <summary>
    /// 设置查询超时时间（毫秒）
    /// </summary>
    /// <param name="timeoutMs">超时时间（毫秒）</param>
    public void SetTimeout(int timeoutMs)
    {
        _timeoutMs = timeoutMs;
    }

    /// <summary>
    /// 执行查询
    /// </summary>
    public void Run()
    {
        // 检查是否超时
        if (_waiting && (DateTime.Now - _lastResponseTime).TotalMilliseconds > _timeoutMs)
        {
            _waiting = false;
        }

        if (!_waiting && _queries.TryDequeue(out var key) &&
            TryRemove(key, out var queryInfo))
        {
            _waiting = true;
            _lastResponseTime = DateTime.Now;
            queryInfo.Action.Invoke();
        }
    }

    /// <summary>
    /// 查询已经响应
    /// </summary>
    public void RspQuery()
    {
        _waiting = false;
        _lastResponseTime = DateTime.Now;
    }

    /// <summary>
    /// 尝试添加查询
    /// </summary>
    /// <param name="queryInfo"></param>
    public void TryAdd(QueryInfo queryInfo)
    {
        if (TryAdd(queryInfo.Name, queryInfo))
        {
            _queries.Enqueue(queryInfo.Name);
        }
    }

    /// <summary>
    /// 开始运行查询
    /// </summary>
    /// <param name="waitTime"></param>
    public void Start(int waitTime = 1500)
    {
        _isRuning = true;

        _thread = new(() =>
        {
            while (_isRuning)
            {
                Run();

                Thread.Sleep(waitTime);
            }
        });

        _thread.Start();
    }

    /// <summary>
    /// 结束运行查询
    /// </summary>
    public void Stop()
    {
        _isRuning = false;
        _queries.Clear();
        Clear();
    }

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
        Stop();
    }
}
