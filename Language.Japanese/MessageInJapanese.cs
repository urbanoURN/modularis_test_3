namespace Language.Message
{
    public class MessageInJapanese : Interface.IMessage
    {
        public string Description
        {
            get { return "Japanese"; }
        }

        public string Message
        {
            get { return "こんにちは"; }
        }
    }
}