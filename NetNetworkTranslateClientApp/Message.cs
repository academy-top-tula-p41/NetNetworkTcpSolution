using System;
using System.Collections.Generic;
using System.Text;

namespace NetNetworkTranslateClientApp
{
    public enum MessageCode
    {
        Translate,
        Add,
        Close
    }
    public class Message
    {
        public MessageCode Code { get; set; } = MessageCode.Translate;
        public string Text { get; set; } = string.Empty;

        public Message() { }
        public Message(MessageCode code, string text)
        {
            Code = code;
            Text = text;
        }
    }
}
