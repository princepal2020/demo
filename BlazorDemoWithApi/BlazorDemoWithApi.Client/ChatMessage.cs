namespace BlazorDemoWithApi
{
    public class ChatMessage
    {
        public int UserId { get; set; }
        public string Sender { get; set; }
        public string Text { get; set; }
        public DateTime Time { get; set; } = DateTime.Now;
        public string message { get; set; }
    }
    public class ChatMessages
    {
        public int SenderId { get; set; }
        public string Message { get; set; }
    }
    public class ChatMessagei
    {
        public bool IsFile { get; set; }
        public string Text { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string FileUrl { get; set; }
        public string CssClass { get; set; }
    }

}
