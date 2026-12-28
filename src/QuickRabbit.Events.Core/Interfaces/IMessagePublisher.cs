using QuickRabbit.Events.Core.Module;

namespace QuickRabbit.Events.Core.Interfaces;

public interface IMessagePublisher : IDisposable
{
    /// <summary>
    /// 发布单条消息
    /// </summary>
    /// <typeparam name="TMessage">消息类型</typeparam>
    /// <param name="message">消息对象</param>
    /// <param name="config">消息配置</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task PublishAsync<TMessage>(
        TMessage message,
        PublishConfig config,
        CancellationToken cancellationToken = default
    );
}
