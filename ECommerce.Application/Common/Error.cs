using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public record Error(string code , string Description , ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure", string Description = "Failure Error Has Occured")
        => new(code, Description, ErrorType.Failure);

        public static Error NotFound(string code = "General.NotFound", string Description = "NotFound Error Has Occured")
        => new(code, Description, ErrorType.NotFound);

        public static Error Forbidden(string code = "General.Forbidden", string Description = "Forbidden Error Has Occured")
        => new(code, Description, ErrorType.Forbidden);

        public static Error Unauthorized(string code = "General.Unauthorized", string Description = "Unauthorized Error Has Occured")
        => new(code, Description, ErrorType.Unauthorized);

        public static Error Conflict(string code = "General.Failure", string Description = "Conflict Error Has Occured")
        => new(code, Description, ErrorType.Conflict);

        public static Error Validation(string code = "General.Validation", string Description = "Validation Error Has Occured")
        => new(code, Description, ErrorType.Validation);

        public static Error InValidCredentials(string code = "General. InValidCredentials", string Description = " InValidCredentials Error Has Occured")
        => new(code, Description, ErrorType.InValidCredentials);

    }

    public enum ErrorType
    {
        Failure = 0,
        NotFound ,
        Forbidden,
        Unauthorized,
        Conflict,
        Validation,
        InValidCredentials

    }
}
