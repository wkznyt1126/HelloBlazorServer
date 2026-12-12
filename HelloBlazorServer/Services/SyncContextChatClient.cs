using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace HelloBlazorServer.Services;

/// <summary>
/// 受け取った更新を、呼び出し元のスレッド（Blazorの同期コンテキスト）に戻してから渡すラッパー
/// </summary>
public sealed class SyncContextChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // ConfigureAwait(false)を付けないので、awaitのあとは元の同期コンテキストに戻る
        await foreach (var update in base.GetStreamingResponseAsync(messages, options, cancellationToken))
        {
            yield return update;
        }
    }
}