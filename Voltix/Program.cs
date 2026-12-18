using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Voltix.BackgroundServices;
using Voltix.Data;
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
// Add services to the container.
builder.Services.AddRazorPages();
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
builder.Services.AddSignalR();
builder.Services.AddScoped<IRealtimeNotifier, RealtimeNotifier>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)

    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; 
        options.ExpireTimeSpan = TimeSpan.FromHours(8); 
    })
    .AddCookie("SubscriberAuth", options =>     
    {
        options.Cookie.Name = "Voltix.Subscriber";
        options.LoginPath = "/Portal/Login";
        options.AccessDeniedPath = "/Portal/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    })
    ;
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SubscriberOnly", policy =>
    {
        policy.AddAuthenticationSchemes("SubscriberAuth");
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Subscriber");
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();
app.MapHub<VoltixHub>("/hubs/voltix");
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();

    
    
    await context.Database.EnsureCreatedAsync();

    await DbInitializer.SeedAsync(context);
}
app.Run();
