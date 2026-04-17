using System;
using System.Collections.Generic;
using System.Text;

namespace AiDesktopPet.App.Ai.Models;
public sealed class AiStreamEvent
{
    public string TextDelta { get; init; } = string.Empty;
    public bool IsCompleted { get; init; }
}
