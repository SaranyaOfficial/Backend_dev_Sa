using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class ResponseModel<T> : ResponseModelBase
    {
        public int Id { get; set; }
        public T Data { get; set; }

        public ResponseModel<T> SetUnauthroizeAccessError(ResponseModel<T> responseModel)
        {
            if (responseModel == null) responseModel = new ResponseModel<T>();
            responseModel.HasError = true;
            responseModel.statusCode = HttpStatusCode.BadRequest;
            responseModel.Message = UnAuthrizeAccess;
            return responseModel;
        }
        public ResponseModel<T> SetBadRequestError(ResponseModel<T> responseModel, string message)
        {
            if (responseModel == null) responseModel = new ResponseModel<T>();
            responseModel.HasError = true;
            responseModel.statusCode = HttpStatusCode.BadRequest;
            responseModel.Message = message;
            return responseModel;
        }
        public ResponseModel<T> SetSuccessResponse(ResponseModel<T> responseModel, string message, T ResponseData, int id = 0)
        {
            if (responseModel == null) responseModel = new ResponseModel<T>();
            responseModel.HasError = false;
            responseModel.statusCode = HttpStatusCode.OK;
            responseModel.Message = message;
            responseModel.Data = ResponseData;
            responseModel.Id = id;
            return responseModel;
        }
        public ResponseModel<T> SetUnhandledError(ResponseModel<T> responseModel)
        {
            if (responseModel == null) responseModel = new ResponseModel<T>();
            responseModel.HasError = true;
            responseModel.statusCode = HttpStatusCode.InternalServerError;
            responseModel.Message = ErrorMessage;
            return responseModel;
        }
    }
    public class PagedResponseModel<T> : ResponseModel<T>
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
    }
}
