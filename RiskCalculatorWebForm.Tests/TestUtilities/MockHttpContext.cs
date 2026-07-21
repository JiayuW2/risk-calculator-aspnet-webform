using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

namespace RiskCalculatorWebForm.Tests.TestUtilities
{
    /// <summary>
    /// Utility class for creating mock HttpContext objects for unit testing
    /// </summary>
    public static class MockHttpContext
    {
        public static HttpContext CreateMockHttpContext()
        {
            var context = new DefaultHttpContext();
            context.Request.QueryString = QueryString.Empty;
            context.Request.ContentType = "application/x-www-form-urlencoded";
            context.Request.Scheme = "http";
            context.Request.Host = new HostString("localhost", 12345);
            context.Request.Path = "/Test.aspx";
            context.Session = new MockSession("TestSessionId12345");
            return context;
        }

        public static HttpContext CreateMockHttpContextWithSession(Dictionary<string, object> sessionData = null)
        {
            var context = new DefaultHttpContext();
            var session = new MockSession("TestSessionId12345");

            // Setup session with data
            if (sessionData != null)
            {
                foreach (var item in sessionData)
                {
                    if (item.Value is string strValue)
                    {
                        session.SetString(item.Key, strValue);
                    }
                    else if (item.Value is int intValue)
                    {
                        session.SetInt32(item.Key, intValue);
                    }
                    else if (item.Value != null)
                    {
                        // Store as string representation for other types
                        session.SetString(item.Key, item.Value.ToString());
                    }
                }
            }

            context.Session = session;
            return context;
        }
    }

    /// <summary>
    /// In-memory implementation of ISession for unit testing.
    /// </summary>
    public class MockSession : ISession
    {
        private readonly Dictionary<string, byte[]> _store = new Dictionary<string, byte[]>();

        public MockSession(string id)
        {
            Id = id;
        }

        public string Id { get; }

        public bool IsAvailable => true;

        public IEnumerable<string> Keys => _store.Keys;

        public void Clear() => _store.Clear();

        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public void Remove(string key) => _store.Remove(key);

        public void Set(string key, byte[] value) => _store[key] = value;

        public bool TryGetValue(string key, out byte[] value) => _store.TryGetValue(key, out value);
    }
}
