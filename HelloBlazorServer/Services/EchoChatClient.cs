using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace HelloBlazorServer.Services;

/// <summary>
/// 受け取ったメッセージをオウム返しするだけのダミーのIChatClient。
/// 本物のAIの代わりに、画面（UIAgent）の動作確認に使う。
/// </summary>
public sealed class EchoChatClient : IChatClient
{
    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var lastUserText = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "";
        var reply = $"「{lastUserText}」って言いましたね！";
        var messageId = Guid.NewGuid().ToString("N");

        // 1文字ずつ返して、ストリーミングっぽく見せる
        foreach (var ch in reply)
        {
            await Task.Delay(50, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, ch.ToString())
            {
                MessageId = messageId,
            };
        }
    }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
        => GetStreamingResponseAsync(messages, options, cancellationToken)
            .ToChatResponseAsync(cancellationToken);

    public object? GetService(Type serviceType, object? serviceKey = null)
        => serviceType == typeof(IChatClient) ? this : null;

    public void Dispose() { }
}