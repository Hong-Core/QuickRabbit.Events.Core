namespace QuickRabbit.Events.Core.Attributes;

/// <summary>
/// QuickRabbitEvent 消息事件特性
/// 作用：
///      - 定义事件消费者
/// 支持：
///     - 支持多事件消费者消费同一个事件 （不会重复消费同一个消息）
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public sealed class QuickRabbitEventAttribute : Attribute
{
    /// <summary>
    /// 事件唯一 ID
    /// </summary>
    public string EventId {  get; set; }

    /// <summary>
    /// 事件版本（支持灰度测试 作用：v1 -> v2 版本处理有变动 流量缓步迁移时）
    /// </summary>
    public string Version { get; set; } = "v1";

    public QuickRabbitEventAttribute(string eventId)
    {
        EventId = eventId;
    }
}
