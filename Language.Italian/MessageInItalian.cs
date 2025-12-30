namespace Language.Message
{
    public class MessageInItalian : Interface.IMessage
    {
        public string Description
        {
            get { return "Italian"; }
        }

        public string Message
        {
            get { return "Ciao"; }
        }
    }
}