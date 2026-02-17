using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class BaseViewModel : ResponseModelBase
    {
        public const string ErrorMessage = "Something went wrong. Please try again later.";
        public const string SuccessMessage = "Successful!";
        public const string UnAuthrizeAccess = "You are not authroized to perform this operation.";
        public int Id { get; set; }
        //public string Message { get; set; }
        //public HttpStatusCode statusCode { get; set; }
        //public string ErrorType { get; set; }
        public dynamic Data { get; set; }
        
        public ExceptionViewModel? Exception { get; set; }
        public dynamic? ErrorDetails { get; set; }
        public void ChangeState(string message, HttpStatusCode code, int id = 0, dynamic data = null)
        {
            this.Id = id;
            this.Message = message;
            this.statusCode = code;
            this.Data = data;
            this.ErrorType = "Toast";
        }
        public void ChangeStateConfirm(string message, HttpStatusCode code, int id = 0, dynamic data = null, dynamic errorDetails = null)
        {
            this.Id = id;
            this.Message = message;
            this.statusCode = code;
            this.Data = data; 
            this.ErrorDetails = errorDetails;
            this.ErrorType = "Confirm";
        }
        public void ChangeStatePopup(string message, HttpStatusCode code, int id = 0, dynamic data = null,dynamic errorDetails=null)
        {
            this.Id = id;
            this.Message = message;
            this.statusCode = code;
            this.Data = data;
            this.ErrorDetails = errorDetails;
            this.ErrorType = "Popup";
        }
        public static ExceptionViewModel? MapException(Exception ex)
        {
            if (ex == null)
                return null;

            if (ex.InnerException == null)
            {
                return new ExceptionViewModel()
                {
                    Message = ex.Message,
                    Source = ex.Source,
                    InnerException = null
                };
            }
            return new ExceptionViewModel()
            {
                Message = ex.Message,
                Source = ex.Source,
                InnerException = MapException(ex.InnerException)
            };
        }
    }
    public class ExceptionViewModel
    {
        public string? Message { get; set; }
        public string? Source { get; set; }
        public ExceptionViewModel? InnerException { get; set; }
    }
}
