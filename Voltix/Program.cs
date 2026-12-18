using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Voltix.BackgroundServices;
using Voltix.Data;
using Voltix.Middleware;
using Voltix.Model;
using Voltix.Services;
using Voltix.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Portal", "/", "SubscriberOnly");
    options.Conventions.AllowAnonymousToAreaPage("Portal", "/Access");
    options.Conventions.AllowAnonymousToAreaPage("Portal", "/Login");

});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ISubscriberService,SubscriberService>();
builder.Services.AddScoped<IMeterReadingService, MeterReadingService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<ITariffService, TariffService>();
builder.Services.AddScoped<ISubscriberPortalService, SubscriberPortalService>();
builder.Services.AddHostedService<DailyInvoiceBackgroundService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddControllers();
builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("PaymentGateways:Stripe"));
builder.Services.AddScoped<IPaymentStrategy, CashPaymentStrategy>();
builder.Services.AddScoped<IPaymentStrategy, CreditCardPaymentStrategy>();
builder.Services.AddScoped<IOwnerService, OwnerService>();
builder.Services.AddScoped<ISubscriberAccessService, SubscriberAccessService>();
builder.Services.AddScoped<PaymentContext>();
builder.Services.AddScoped<ISubscriberAccountService, SubscriberAccountService>();
builder.Services.AddScoped<IOwnerDashboardService, OwnerDashboardService>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IUsageAlertService, UsageAlertService>();
builder.Services.AddScoped<IStripePaymentService, StripePaymentService>();
builder.Services.AddScoped<IDeviceKeyService, DeviceKeyService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ILoginThrottle, LoginThrottle>();
builder.Services.AddSingleton<DevicePushRateLimiter>();
builder.Services.AddSignalR();
builder.Services.AddScoped<IRealtimeNotifier, RealtimeNotifier>();

// ---------- HTTPS / cookies ----------
builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
});
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    })
    .AddCookie("SubscriberAuth", options =>
    {
        options.Cookie.Name = "Voltix.Subscriber";
        options.LoginPath = "/Portal/Login";
        options.AccessDeniedPath = "/Portal/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SubscriberOnly", policy =>
    {
        policy.AddAuthenticationSchemes("SubscriberAuth");
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Subscriber");
    });
});

// ---------- Rate limiting ----------
static string ClientIp(HttpContext context) =>
    context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        return ValueTask.CompletedTask;
    };

    // ESP32 push: hadd la kell IP (el hadd la kell meter bel controller)
    options.AddPolicy("DevicePushIp", context =>
        RateLimitPartition.GetFixedWindowLimiter("push:" + ClientIp(context), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 120,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    // Safhet el login (owner w moushtarik): hadd la kell IP, ma3 el lockout la kell account
    options.AddPolicy("LoginIp", context =>
        RateLimitPartition.GetFixedWindowLimiter("login:" + ClientIp(context), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 30,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();
app.MapHub<VoltixHub>("/hubs/voltix");
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();

    // El DB btetbana bel migrations bas (EnsureCreated ma byetjama3 ma3 el migrations)
    await context.Database.MigrateAsync();

    await DbInitializer.SeedAsync(context);
}
app.Run();
