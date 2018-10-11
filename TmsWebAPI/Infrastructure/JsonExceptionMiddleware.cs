using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TmsWebAPI.Infrastructure.Model;

namespace TmsWebAPI.Infrastructure
{
    public sealed class JsonExceptionMiddleware
    {
        public const string DefaultErrorMessage = "A server error occurred.";

        private readonly IHostingEnvironment _env;
        private readonly JsonSerializer _serializer;
        private readonly Log.ILogger _logger;

        public JsonExceptionMiddleware(IHostingEnvironment env, Log.ILogger logger)
        {
            _env = env;
            _logger = logger;
            _serializer = new JsonSerializer();
            _serializer.ContractResolver = new CamelCasePropertyNamesContractResolver();
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            if (ex == null) return;

            var error = BuildError(ex, _env, _logger);

            using (var writer = new StreamWriter(context.Response.Body))
            {
                _serializer.Serialize(writer, error);
                await writer.FlushAsync().ConfigureAwait(false);
            }
        }

        private static ApiError BuildError(Exception ex, IHostingEnvironment env, Log.ILogger logger)
        {
            var error = new ApiError();

            error.Message = ex.Message;
            error.Detail = ex.StackTrace;

            //if (env.IsDevelopment())
            //{
            //    error.Message = ex.Message;
            //    error.Detail = ex.StackTrace;
            //}
            //else
            //{
            //    error.Message = DefaultErrorMessage;
            //    error.Detail = ex.Message;
            //}

            logger.Error(ex);

            return error;
        }
    }
}
