namespace VuexyBase.Application.Application.ViewModels
{
    public class ErrorViewModel
    {
        public int StatusCode { get; set; }
        public string ErrorId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public DateTime Timestamp { get; set; }
        public string RequestPath { get; set; }
    }
}
