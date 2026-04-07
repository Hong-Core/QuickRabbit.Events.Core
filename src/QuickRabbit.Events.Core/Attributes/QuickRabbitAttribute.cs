namespace QuickRabbit.Events.Core.Attributes;

/// <summary>
/// QuickRabbit 消息事件特性
/// 作用：
///     - 开启队列绑定队列消费
/// 支持：
///     - 多类使用同一队列消费 方便扩展事件者
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class QuickRabbitAttribute : Attribute
{
    /// <summary>
    /// 交换机名称（必须）
    /// </summary>
    public string ExchangeName { get; set; } = string.Empty;

    /// <summary>
    /// 交换机类型（ExchangeType 默认 Direct）
    /// 可选：direct / fanout / topic
    /// </summary>
    public string ExchangeType { get; set; } = RabbitMQ.Client.ExchangeType.Direct;

    /// <summary>
    /// 路由键（Direct / Topic 必填，Fanout 可留空）
    /// 用于交换机将消息路由到绑定队列
    /// </summary>
    public string RoutingKey { get; set; } = "default_quick_rabbit";

    /// <summary>
    /// 队列名称（必须）
    /// 用于交换机绑定队列
    /// </summary>
    public string QueueName { get; set; } = "default_quick_rabbit_queue";

    /// <summary>
    /// 队列是否持久化
    /// 注意：
    /// - 开启消息持久化时必须将队列持久化，否则消息重启后会丢失
    /// - durable = true：队列重启后仍存在
    /// - durable = false：队列重启后消失
    /// 生产环境通常建议 true
    /// </summary>
    public bool Durable { get; set; } = true;

    /// <summary>
    /// 队列是否自动删除
    /// 作用：
    /// - true：当队列没有消费者绑定或所有连接关闭后，队列会自动删除
    /// - false：队列不会自动删除，适合持久化业务队列
    /// 生产环境通常建议 false
    /// </summary>
    public bool AutoDelete { get; set; } = false;

    public QuickRabbitAttribute(string exchangeName)
    {
        ExchangeName = exchangeName;
    }
}
