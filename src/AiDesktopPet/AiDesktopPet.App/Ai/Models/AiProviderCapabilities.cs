using System;
using System.Collections.Generic;
using System.Text;

namespace AiDesktopPet.App.Ai.Models;
public sealed class AiProviderCapabilities
{
    public bool SupportsStreaming {  get; init; }
    public bool SupportsImages {  get; init; }
    public bool SupportsToolCalling {  get; init; }
    public bool SupportsSystemPrompt { get; init; }
}
