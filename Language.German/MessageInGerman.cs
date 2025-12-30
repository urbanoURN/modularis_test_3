namespace Language.Message
{
    public class MessageInGerman : Interface.IMessage
    {
        public string Description
        {
            get { return "German"; }
        }

        public string Message
        {
            get { return "Guten Tag"; }
        }
    }
}