namespace Maui_Showcase.MVVM.Model
{
    public class Response
    {
        public int StatusCode { get; private set; }
        public string StatusMessage { get; private set; }
        public string Status { get; private set; }

        public Response(int statusCode, string statusMessage, string status) 
        {
            Status = status;
            StatusCode = statusCode;
            StatusMessage = statusMessage;
        }
    }
}
