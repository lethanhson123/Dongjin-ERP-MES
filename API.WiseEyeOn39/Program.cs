using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ========== 1. CẤU HÌNH CƠ BẢN ==========
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.PropertyNamingPolicy = null);

// ========== 2. API VERSIONING ==========
builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ReportApiVersions = true;
    opt.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("x-api-version"),
        new MediaTypeApiVersionReader("x-api-version"));
});

builder.Services.AddVersionedApiExplorer(setup =>
{
    setup.GroupNameFormat = "'v'VVV";
    setup.SubstituteApiVersionInUrl = true;
});

// ========== 3. JWT AUTHENTICATION ==========
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new Exception("JWT Key not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "JWTAuthenticationServer";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "JWTServicePostmanClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero,
            RequireExpirationTime = true
        };
    });

// ========== 4. CORS đọc từ Appseting nếu không có tạo mặc định ==========
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
if (allowedOrigins == null || allowedOrigins.Length == 0)
{
    allowedOrigins = new[]
    {
        "http://localhost:4200",
        "http://localhost:5081",
        "http://192.168.100.155",
        "http://192.168.103.221"
    };
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("StrictCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// ========== 5. RATE LIMITING ==========
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        var userId = httpContext.User?.FindFirst("userId")?.Value ??
                     httpContext.User?.Identity?.Name ??
                     httpContext.Connection.RemoteIpAddress?.ToString() ??
                     "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(userId, partition =>
            new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            });
    });

    options.RejectionStatusCode = 429;
});

// ========== 6. GIỚI HẠN UPLOAD - ĐỌC TỪ APPSETTINGS ==========
// Đọc MaxFileSize từ appsettings.json (mặc định 100MB nếu không có)
var maxFileSize = builder.Configuration.GetValue<long>("UploadSettings:MaxFileSize", 104857600);
var maxFileSizeMB = maxFileSize / (1024 * 1024);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = maxFileSize;
    serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
    serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
});

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = (int)(maxFileSize * 2); // Cho phép form data lớn hơn 1 chút
    options.MultipartBodyLengthLimit = maxFileSize;
    options.MemoryBufferThreshold = 1048576; // 1MB
});

// ========== 7. SWAGGER ==========
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MES API V1", Version = "v1" });
    c.SwaggerDoc("v2", new OpenApiInfo { Title = "MES API V2", Version = "v2" });
    c.SwaggerDoc("v3", new OpenApiInfo { Title = "MES API V3", Version = "v3" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập token: Bearer {your_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// ========== 8. ĐĂNG KÝ SERVICES ==========
builder.Services.AddService();
builder.Services.AddContext();
builder.Services.AddRepository();

var app = builder.Build();

// ========== 9. SECURITY HEADERS ==========
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Add("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
    await next();
});

// ========== 10. SWAGGER UI ==========
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MES API V1");
    options.SwaggerEndpoint("/swagger/v2/swagger.json", "MES API V2");
    options.SwaggerEndpoint("/swagger/v3/swagger.json", "MES API V3");
});

// ========== 11. MIDDLEWARE ==========
app.UseHttpsRedirection();
app.UseCors("StrictCors");
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

// ========== 12. REQUEST LOGGING ==========
app.Use(async (context, next) =>
{
    var ip = context.Connection.RemoteIpAddress?.ToString();
    var path = context.Request.Path;
    var method = context.Request.Method;

    if (path.ToString().Contains("../") ||
        path.ToString().Contains("..\\") ||
        path.ToString().Contains(".env"))
    {
        Console.WriteLine($"SUSPICIOUS REQUEST: {method} {path} from {ip}");
    }

    await next();
});

// ========== 13. ENDPOINTS ==========
app.MapControllers();

app.Run();