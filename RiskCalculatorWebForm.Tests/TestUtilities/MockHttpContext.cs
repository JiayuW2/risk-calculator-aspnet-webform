using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Moq;

namespace RiskCalculatorWebForm.Tests.TestUtilities
{
    /// <summary>
    /// Utility class for creating mock HttpContext objects for unit testing
    /// </summary>
    public static class MockHttpContext
    {
        public static HttpContext CreateMockHttpContext()
        {
            var mockContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();
            var mockResponse = new Mock<HttpResponse>();
            var mockSession = new Mock<ISession>();

            // Setup request
            mockRequest.Setup(r => r.Query).Returns(new QueryCollection());
            mockRequest.Setup(r => r.Form).Returns(new FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>()));
            mockRequest.Setup(r => r.Cookies).Returns(Mock.Of<IRequestCookieCollection>());
            mockRequest.Setup(r => r.Scheme).Returns("http");
            mockRequest.Setup(r => r.Host).Returns(new HostString("localhost", 12345));
            mockRequest.Setup(r => r.Path).Returns(new PathString("/Test.aspx"));
            mockRequest.Setup(r => r.PathBase).Returns(new PathString(string.Empty));
            mockRequest.Setup(r => r.QueryString).Returns(new QueryString(string.Empty));

            // Setup response
            mockResponse.Setup(r => r.Cookies).Returns(Mock.Of<IResponseCookies>());

            // Setup session
            mockSession.Setup(s => s.Id).Returns("TestSessionId12345");

            // Setup context
            mockContext.Setup(c => c.Request).Returns(mockRequest.Object);
            mockContext.Setup(c => c.Response).Returns(mockResponse.Object);
            mockContext.Setup(c => c.Session).Returns(mockSession.Object);

            return mockContext.Object;
        }

        public static HttpContext CreateMockHttpContextWithSession(Dictionary<string, object> sessionData = null)
        {
            var mockContext = new Mock<HttpContext>();
            var mockSession = new Mock<ISession>();

            // Setup session with data
            if (sessionData != null)
            {
                foreach (var item in sessionData)
                {
                    if (item.Value is string strValue)
                    {
                        var bytes = Encoding.UTF8.GetBytes(strValue);
                        mockSession.Setup(s => s.TryGetValue(item.Key, out bytes)).Returns(true);
                    }
                    else if (item.Value != null)
                    {
                        // For non-string values, serialize as string representation
                        var bytes = Encoding.UTF8.GetBytes(item.Value.ToString());
                        mockSession.Setup(s => s.TryGetValue(item.Key, out bytes)).Returns(true);
                    }
                }
            }

            mockSession.Setup(s => s.Id).Returns("TestSessionId12345");
            mockContext.Setup(c => c.Session).Returns(mockSession.Object);

            return mockContext.Object;
        }
    }
}
