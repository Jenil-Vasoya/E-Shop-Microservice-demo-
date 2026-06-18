using System;
using System.Collections.Generic;

namespace NexusBridge.Shared.Exceptions
{
    public enum ErrorType
    {
        BadRequest,
        NotFound,
        Conflict,
        Forbidden,
        Validation
    }

    public class ValidationErrorField
    {
        public string Field { get; }
        public string Message { get; }

        public ValidationErrorField(string field, string message)
        {
            Field = field;
            Message = message;
        }
    }

    public class AppException : Exception
    {
        public ErrorType ErrorType { get; }
        public string? ErrorCode { get; }
        public IEnumerable<ValidationErrorField>? ValidationErrors { get; }

        public AppException(ErrorType errorType, string message, string? errorCode = null)
            : base(message)
        {
            ErrorType = errorType;
            ErrorCode = errorCode;
        }

        public AppException(string message, IEnumerable<ValidationErrorField> validationErrors)
            : base(message)
        {
            ErrorType = ErrorType.Validation;
            ValidationErrors = validationErrors;
        }
    }
}
