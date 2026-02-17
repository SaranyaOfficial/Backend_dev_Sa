using System.Net;

namespace QuiltTracker.Shared.ViewModel
{
    public class ResponseModelBase
    {
        public const string ErrorMessage = "Something went wrong. Please try again later.";
        public const string SuccessMessage = "Successful!";
        public const string UnAuthrizeAccess = "You are not authroized to perform this operation.";
        public bool HasError { get; set; }
        public string Message { get; set; } = string.Empty;
        public HttpStatusCode statusCode { get; set; }
        public string ErrorType { get; set; } = string.Empty;
    }
}