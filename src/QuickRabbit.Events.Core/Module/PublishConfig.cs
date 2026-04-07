namespace QuickRabbit.Events.Core.Module;

/// <summary>
/// 通用消息发布配置
/// </summary>
public sealed class PublishConfig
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
    /// 路由键（Direct/Topic 必填，Fanout可空）
    /// </summary>
    public string RoutingKey { get; set; } = string.Empty;

    /// <summary>
    /// 事件唯一 ID
    /// </summary>
    public string EventId { get; set; }

    /// <summary>
    /// 交换机是否持久化（生产建议：true）
    /// 作用：重启MQ时是否继续存活
    /// </summary>
    public bool Durable { get; set; } = true;

    /// <summary>
    /// 是否自动删除交换机
    /// 作用：当 没有队列绑定 或 所有连接关闭 后自动删除
    /// 通俗理解：没用就丢
    /// </summary>
    public bool AutoDelete { get; set; } = false;

    /// <summary>
    /// 是否启用 mandatory
    /// true：未路由到任何队列时触发 BasicReturn
    /// false：消息可能静默丢弃
    /// </summary>
    public bool Mandatory { get; set; } = true;

    /// <summary>
    /// 是否启用发布确认（强烈建议 true）
    /// 注意优先级高于DI注入
    /// </summary>
    public bool EnableConfirm { get; set; } = true;

    /// <summary>
    /// 发布确认超时时间
    /// 注意优先级高于DI注入
    /// </summary>
    public TimeSpan ConfirmTimeout { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// 是否自动声明交换机（不存在时自动创建）
    /// </summary>
    public bool DeclareExchange { get; set; } = true;

    /// <summary>
    /// 消息持久化 （生产建议：开启）
    /// 作用：消息存入磁盘
    /// 注意：开启消息持久化 必须开启队列持久化否则消息依旧会丢失 因为没地方存
    /// </summary>
    public bool Persistent {  get; set; } = true;

    /// <summary>
    /// 消息元信息（强类型 Header / Metadata）
    /// </summary>
    public MessageMetadata Metadata { get; set; } = new MessageMetadata();
}