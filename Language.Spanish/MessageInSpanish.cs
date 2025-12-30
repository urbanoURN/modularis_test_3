namespace Language.Message
{
    public class MessageInSpanish : Interface.IMessage
    {
        public string Description
        {
            get { return "Spanish"; }
        }

        public string Message
        {
            get { return "Hola"; }
        }
    }
}