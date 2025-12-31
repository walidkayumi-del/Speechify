using App1.Models.EventArgs;
using System;

namespace App1.Models.Interfaces
{
    public interface IAudioToTextVoskModel
    {
        event EventHandler<TextEventArgs> TextHasChanged;
        event EventHandler<string>? PartialTextAvailable;
        void Start();
        void Stop();
    }
}
