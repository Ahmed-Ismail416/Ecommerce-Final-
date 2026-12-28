using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.Common
{
    public sealed record Error(string code, string message, ErrorType type)
    {

        public static Error Failure(string code = "General.Failure", string message = "General Failure has occurred.") 
            => new(code, message, ErrorType.Failure);
        public static Error Validation(string code ="General.Validation", string message = "General Validation error has occurred.") 
            => new(code, message, ErrorType.Validation);

        public static Error NotFound(string code ="General.NotFound", string message = "General Not Found error has occurred.") 
            => new(code, message, ErrorType.NotFound);

        public static Error Unauthorized(string code = "General.Unauthorized", string message = "General Unauthorized error has occurred.") 
            => new(code, message, ErrorType.Unauthorized);

        public static Error Forbidden(string code = "General.Forbidden", string message = "General Forbidden error has occurred.") 
            => new(code, message, ErrorType.Forbidden);

        public static Error Conflict(string code = "General.Conflict", string message = "General Conflict error has occurred.") 
            => new(code, message, ErrorType.Conflict);
        public static Error BadRequest(string code = "General.BadRequest", string message = "General Bad Request error has occurred.") => new(code, message, ErrorType.BadRequest);

        public static Error InternalServerError(string code = "General.InternalServerError", string message = "General Internal Server Error has occurred.") => new(code, message, ErrorType.InternalServerError);


    }




    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure = 0,
        Validation= 1 ,
        NotFound= 2,
        Unauthorized= 3,
        Forbidden= 4,
        Conflict= 5,
        InternalServerError= 6,
        BadRequest = 7  
    }
}
