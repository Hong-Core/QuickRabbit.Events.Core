namespace QuickRabbit.Events.Core.Module;

/// <summary>
/// 消息元信息（Header / Metadata）
/// </summary>
public sealed class MessageMetadata
{
    /// <summary>
    /// 消息唯一 ID（用于幂等）
    /// </summary>
    public string? MessageId { get; set; }

    /// <summary>
    /// 版本 (支持灰度测试 作用：v1 -> v2 版本处理有变动 流量缓步迁移时)
    /// </summary>
    public string? Version { get; set; } = "v1";

    /// <summary>
    /// 消息优先级
    /// </summary>
    public byte? Priority { get; set; }

    /// <summary>
    /// 消息过期时间（TTL）
    /// </summary>
    public TimeSpan? Expiration { get; set; }

    /// <summary>
    /// 延迟发送
    /// </summary>
    public TimeSpan? Delay { get; set; }
}