namespace QuickRabbit.Events.Core.Module;

/// <summary>
/// RabbitMQ 连接配置
/// </summary>
public class QuickRabbitOptions
{
    /// <summary>
    /// 客户端提供的连接名称
    /// 作用：微服务架构 方便识别节点对应的是哪一台机器
    /// </summary>
    public string ClientProvidedName { get; set; }

    /// <summary>
    /// RabbitMQ 主机名
    /// </summary>
    public string HostName { get; set; } = "localhost";

    /// <summary>
    /// 用户名
    /// </summary>
    public string UserName { get; set; } = "guest";

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = "guest";

    /// <summary>
    /// 端口号，默认 5672
    /// </summary>
    public int Port { get; set; } = 5672;

    /// <summary>
    /// 虚拟主机，默认 /
    /// </summary>
    public string VirtualHost { get; set; } = "/";

    /// <summary>
    /// 使用 URI 连接（优先使用 Uri）
    /// </summary>
    public string Uri { get; set; }

    /// <summary>
    /// 集群模式节点列表
    /// </summary>
    public string[] ClusterNodes { get; set; }

    /// <summary>
    /// 心跳间隔，秒
    /// </summary>
    public ushort RequestedHeartbeat { get; set; } = 60;

    /// <summary>
    /// 连接超时时间，毫秒
    /// </summary>
    public int RequestedConnectionTimeout { get; set; } = 30000;

    /// <summary>
    /// 是否启用 SSL/TLS
    /// </summary>
    public bool SslEnabled { get; set; } = false;

    /// <summary>
    /// SSL 版本，可选
    /// </summary>
    public System.Security.Authentication.SslProtocols SslProtocol { get; set; } =
        System.Security.Authentication.SslProtocols.None;

    /// <summary>
    /// 是否自动恢复连接（ConnectionFactory.AutomaticRecoveryEnabled）
    /// </summary>
    public bool AutomaticRecoveryEnabled { get; set; } = true;

    /// <summary>
    /// 网络恢复间隔，毫秒
    /// </summary>
    public int NetworkRecoveryInterval { get; set; } = 5000;

    /// <summary>
    /// 最大通道数限制 默认上限2047
    /// 小系统默认即可（null）。
    /// 高并发系统可以设置，例如 50~200，根据服务器承载能力调整。
    /// </summary>
    public int? RequestedChannelMax { get; set; }

    /// <summary>
    /// AMQP拆桢 提高吞吐量
    /// 最大帧大小，字节 默认1MB
    /// 小消息（< 128KB）：不需要改，默认即可。
    /// 大消息（> 1MB）：可以适当调大 RequestedFrameMax，比如 1~4MB。
    /// </summary>
    public int? RequestedFrameMax { get; set; } = 1024 * 1024;

    /// <summary>
    /// 是否开启生产者发布确认模式
    /// 默认开启 （消息如果没被入队则抛出异常）
    /// </summary>
    public bool IsPublishAck { get; set; } = true;

    /// <summary>
    /// 发布确认超时时间
    /// </summary>
    public TimeSpan ConfirmTimeout { get; set; } = TimeSpan.FromSeconds(5);
}
