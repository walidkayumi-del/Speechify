using System;

namespace App1.Models.EventArgs
{
    public class TextEventArgs: System.EventArgs
    {
        public string Text
        {
            get;
        }

        public TextEventArgs(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentNullException(nameof(text));
            }

            Text = text;
        }
    }
}
