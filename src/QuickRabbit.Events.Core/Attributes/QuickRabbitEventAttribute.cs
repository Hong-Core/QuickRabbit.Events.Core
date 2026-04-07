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
    public string EventId {  get; set; }
}
