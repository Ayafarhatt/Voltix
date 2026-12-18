namespace Voltix.Middleware
{
    // Headers aamne la kell el jawabat. Ma fi CSP kamel: el CDN w el scripts el inline btetkassar.
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            // frame-ancestors bas: ma byemna3 chi men el scripts/styles
            headers["Content-Security-Policy"] = "frame-ancestors 'none'";

            return _next(context);
        }
    }
}
