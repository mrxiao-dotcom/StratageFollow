using Ctp.Sdk.Data.Fields;
using Trade.Client.Core;

namespace Trade.BlazorApp
{
    public class TraderStore
    {
        private readonly List<TradeField> _tradeList = [];
        public IEnumerable<TradeField> TradeList => _tradeList;
        private readonly ITradeClient _tradeClient;

        public TraderStore(ITradeClient tradeClient)
        {
            _tradeClient = tradeClient;

            _tradeClient.ClientContext.OnCallBack += OnCallBack;
        }

        private void OnCallBack(string name, object? data, RspInfoField? rspInfo)
        {
            switch (name)
            {
                case nameof(OnRtnOrder):
                    if (data is OrderField order)
                    {
                        OnRtnOrder(order);
                    }
                    break;
                case nameof(OnRtnTrade):
                    if (data is TradeField trade)
                    {
                        OnRtnTrade(trade);
                    }
                    break;
            }
        }

        public string GetApiVersion()
        {
            return _tradeClient.GetApiVersion();
        }

        private readonly List<OrderField> _orderList = [];

        public IEnumerable<OrderField> OrderList => _orderList;

        private void OnRtnOrder(OrderField order)
        {
            var existingOrder = _orderList.FirstOrDefault(o => o.GetRefKey() == order.GetRefKey());
            if (existingOrder != null)
            {
                var index = _orderList.IndexOf(existingOrder);
                _orderList[index] = order;
            }
            else
            {
                _orderList.Insert(0, order);
            }

            _onRtnOrderAction?.Invoke(_orderList);
        }

        private Action<List<OrderField>>? _onRtnOrderAction;

        public void SubscribeOrder(Action<List<OrderField>> onRtnOrderAction)
        {
            _onRtnOrderAction = onRtnOrderAction;
        }

        private Action<List<TradeField>>? _onRtnTradeAction;

        public void SubscribeTrade(Action<List<TradeField>> onRtnTradeAction)
        {
            _onRtnTradeAction = onRtnTradeAction;
        }

        private void OnRtnTrade(TradeField trade)
        {
            var existingTrade = _tradeList.FirstOrDefault(t => t.TradeId == trade.TradeId);
            if (existingTrade != null)
            {
                var index = _tradeList.IndexOf(existingTrade);
                _tradeList[index] = trade;
            }
            else
            {
                _tradeList.Insert(0, trade);
            }

            _onRtnTradeAction?.Invoke(_tradeList);
        }
    }
}
