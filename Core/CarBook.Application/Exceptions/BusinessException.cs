using System;

namespace CarBook.Application.Exceptions
{
    // İş kuralı ihlallerinde fırlatılıyor (örn. aynı kullanıcı adıyla ikinci kayıt).
    // WebApi'deki ExceptionHandlingMiddleware bunu 400 (Bad Request) cevabına çeviriyor.
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message)
        {
        }
    }
}
