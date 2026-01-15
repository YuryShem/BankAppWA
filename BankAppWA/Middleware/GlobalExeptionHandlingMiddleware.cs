using BankAppWA.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BankAppWA.Middleware
{
    public class GlobalExeptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _env;

        public GlobalExeptionHandlingMiddleware(RequestDelegate next, IHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var problem = new ProblemDetails { Instance = context.Request.Path };
                int status = StatusCodes.Status500InternalServerError;

                switch (ex)
                {
                    case AccountException ae:
                        status = StatusCodes.Status422UnprocessableEntity;
                        problem.Title = "Non-existent ID";
                        problem.Detail = _env.IsDevelopment() ? ex.ToString() : ex.Message;
                        break;
                    case PersonException pe:
                        status = StatusCodes.Status422UnprocessableEntity;
                        problem.Title = "Non-existent ID";
                        problem.Detail = _env.IsDevelopment() ? ex.ToString() : ex.Message;
                        break;
                    case InsufficientFundsException ife:
                        status = StatusCodes.Status422UnprocessableEntity;
                        problem.Title = "Insufficient funds";
                        problem.Detail = _env.IsDevelopment() ? ex.ToString() : ex.Message;
                        break;
                    case TransferingMoneyException tme:
                        status = StatusCodes.Status422UnprocessableEntity;
                        problem.Title = "Non-existent ID or IBAN";
                        problem.Detail = _env.IsDevelopment() ? ex.ToString() : ex.Message;
                        problem.Extensions["ID"] = tme.Id;
                        problem.Extensions["IBAN"] = tme.IBAN;
                        break;
                    case CreatingAccountException cae:
                        status = StatusCodes.Status422UnprocessableEntity;
                        problem.Title = "Non-existent PersonId or AccountTypeId";
                        problem.Detail = _env.IsDevelopment() ? ex.ToString() : ex.Message;
                        problem.Extensions["PersonId"] = cae.PersonId;
                        problem.Extensions["AccountTypeId"] = cae.AccountTypeId;
                        break;
                    default:
                        status = StatusCodes.Status500InternalServerError;
                        problem.Title = "An unexpected error occured";
                        problem.Detail = _env.IsDevelopment() ? ex.ToString() : "An internal error occured";
                        break;
                }

                context.Response.StatusCode = status;
                context.Response.ContentType = "application/problem+json";

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problem, options));
            }
        }
    }
}
