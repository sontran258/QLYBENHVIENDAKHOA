using API;
using BLL;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.OpenApi.Models;
using System.Text.Json;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Hospital")
    ?? throw new InvalidOperationException("Cần cấu hình ConnectionStrings__Hospital.");
builder.Services.AddHospital(connection);
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options => options.AddPolicy("LiveServer", policy => policy
        .WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
        .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
        .WithHeaders("Authorization", "Content-Type")));
}
builder.Services.AddScoped<IPasswordHasher<string>, PasswordHasher<string>>();
builder.Services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210000);
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
    o.JsonSerializerOptions.Converters.Add(new UtcConverter());
});
builder.Services.AddAuthentication(BearerTokenDefaults.AuthenticationScheme)
    .AddBearerToken(o => o.BearerTokenExpiration = TimeSpan.FromMinutes(30));
builder.Services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser().Build());
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.OperationFilter<TenChucNangTiengViet>();
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "Quản lý bệnh viện đa khoa", Version = "v1" });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Dán accessToken trả về từ /api/auth/login."
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        }] = Array.Empty<string>()
    });
});

var app = builder.Build();
if (args.Contains("--seed-demo"))
{
    if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Chỉ tạo mẫu trong Development.");
    await using var scope = app.Services.CreateAsyncScope();
    await DemoEnvironment.Create(scope.ServiceProvider.GetRequiredService<DemoService>());
    return;
}

app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.CacheControl = "no-store";
    try { await next(); }
    catch (Exception ex) when (!ctx.Response.HasStarted)
    {
        var (status, message) = ex switch
        {
            HospitalException h => (h.Status, h.Message),
            SqlException { Number: 2601 or 2627 } => (409, "Trùng dữ liệu hoặc giường/bệnh nhân đang có đợt nhập viện."),
            SqlException { Number: 547 } => (400, "Dữ liệu tham chiếu hoặc điều kiện không hợp lệ."),
            SqlException { Number: 1205 } => (409, "Xung đột cập nhật. Vui lòng thử lại."),
            SqlException => (503, "Lỗi cơ sở dữ liệu. Kiểm tra SQL Server và cấu hình."),
            _ => (500, "Lỗi xử lý yêu cầu.")
        };
        if (status >= 500) app.Logger.LogError("Request {Trace} failed: {Type} SQL {Number} at {Stack}",
            ctx.TraceIdentifier, ex.GetType().Name, (ex as SqlException)?.Number, ex.StackTrace);
        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(new { message, traceId = ctx.TraceIdentifier });
    }
});
if (app.Environment.IsDevelopment())
{
    app.Use(async (ctx, next) =>
    {
        if (ctx.Connection.RemoteIpAddress is not { } ip || !System.Net.IPAddress.IsLoopback(ip))
        {
            ctx.Response.StatusCode = 403;
            return;
        }
        await next();
    });
    app.UseSwagger();
    app.UseSwaggerUI(o => o.DocumentTitle = "Quản lý bệnh viện đa khoa");
}
else
{
    app.UseHsts();
    app.Use(async (ctx, next) =>
    {
        if (!ctx.Request.IsHttps) { ctx.Response.StatusCode = 400; return; }
        await next();
    });
}
app.UseRouting();
if (app.Environment.IsDevelopment())
{
    app.UseCors("LiveServer");
}
app.UseRateLimiter();
app.UseAuthentication();
app.Use(async (ctx, next) =>
{
    if (ctx.User.Identity?.IsAuthenticated == true)
    {
        var actor = await ctx.RequestServices.GetRequiredService<AccountService>().LayTaiKhoanHienTai(ctx.User.Identity.Name!);
        if (actor == null || !ctx.User.IsInRole(actor.Role) ||
            ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value != actor.Id.ToString())
        {
            ctx.Response.StatusCode = 401;
            return;
        }
        ctx.Items[typeof(Account)] = actor;
    }
    await next();
});
app.UseAuthorization();
app.MapControllers();
app.Run();
