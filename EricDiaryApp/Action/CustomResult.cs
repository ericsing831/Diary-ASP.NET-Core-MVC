using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace EricDiaryApp.Action
{
    public class CustomResult : ActionResult
    {
        private readonly string _message;
        private readonly int _statusCode;

        public CustomResult(string message, int statusCode) 
        {
            _message = message;
            _statusCode = statusCode;
        }
        public override async Task ExecuteResultAsync(ActionContext context)
        {
            var json = JsonConverter.SerializeObject(new { message = _message });
            context.HttpContext.Response.StatusCode = _statusCode;
            context.HttpContext.Response.ContentType = "application/json";
            await context.HttpContext.Response.WriteAsync(json);
        }
    }
}
