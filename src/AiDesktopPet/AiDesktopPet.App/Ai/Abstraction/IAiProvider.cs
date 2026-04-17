using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AiDesktopPet.App.Ai.Models;

namespace AiDesktopPet.App.Ai.Abstraction;

public interface IAiProvider
{
    string ProviderId {  get; }

    AiProviderCapabilities Capabilities { get; }

    Task<AiChatResponse> ChatAsync(
        AiChatRequest request,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<AiStreamEvent> StreamChatAsync(
        AiChatRequest request,
        CancellationToken cancellationToken = default);
}
