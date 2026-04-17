using System;
using System.Collections.Generic;
using System.Text;

namespace AiDesktopPet.App.Ai.Models;
public sealed class AiChatRequest
{
    public string Model {  get; init; }=string.Empty;
    public string? SystemPrompt {  get; init; }
}
