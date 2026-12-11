using api_web_new.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace api_web_new.Tests
{
    public class GlobalExceptionHandlerMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_CallsNext_WhenNoException()
        {
            var loggerMock = new Mock<ILogger<GlobalExceptionHandlerMiddleware>>();
            var nextCalled = false;
            var middleware = new GlobalExceptionHandlerMiddleware(_ => { nextCalled = true; return Task.CompletedTask; }, loggerMock.Object);

            var context = new DefaultHttpContext();
            await middleware.InvokeAsync(context);

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task InvokeAsync_Returns500_WhenExceptionThrown()
        {
            var loggerMock = new Mock<ILogger<GlobalExceptionHandlerMiddleware>>();
            var middleware = new GlobalExceptionHandlerMiddleware(_ => throw new Exception("Boom"), loggerMock.Object);

            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            await middleware.InvokeAsync(context);

            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        }
    }
}
