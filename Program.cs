using GiaPha.Api.Data;
using GiaPha.Api.Services.Persons;
using GiaPha.Api.Services.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using GiaPha.Api.Services.Unions;
using GiaPha.Api.Services.Relations;
using GiaPha.Api.Services.Places;
using GiaPha.Api.Services.Events;
using GiaPha.Api.Services.Sources;
using GiaPha.Api.Services.MediaSrv;
using GiaPha.Api.Services.Users;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// EF MySQL
var cs = builder.Configuration.GetConnectionString("Default")!;
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseMySql(cs, ServerVersion.AutoDetect(cs));
});

// DI services
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IUnionService, UnionService>();
builder.Services.AddScoped<IParentChildService, ParentChildService>();
builder.Services.AddScoped<IPlaceService, PlaceService>();
builder.Services.AddScoped<IEventTypeService, EventTypeService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ISourceService, SourceService>();
builder.Services.AddScoped<ICitationService, CitationService>();
builder.Services.AddScoped<IMediaService, MediaService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Đặt tên & version rõ ràng
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GiaPha API",
        Version = "v1"
    });

    // Tránh lỗi "Conflicting schemaIds" khi có nhiều DTO cùng tên ở namespace khác nhau
    c.CustomSchemaIds(type => type.FullName);
});

const string FrontendOrigin = "http://localhost:5173";
builder.Services.AddCors(o =>
{
    o.AddPolicy("Frontend", p => p
        .WithOrigins(FrontendOrigin)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials() // QUAN TRỌNG để gửi cookie
    );
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "gp_auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS
        options.Cookie.SameSite = SameSiteMode.Lax; // phù hợp SPA + form POST
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);

        // API: đừng redirect 302 khi 401/403
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    // policy theo role trong cookie claim "role"
options.AddPolicy("EditorOrAbove", policy =>
    policy.RequireAssertion(ctx =>
        ctx.User.IsInRole("owner") || ctx.User.IsInRole("editor")));
});
builder.Services.AddControllers();
var app = builder.Build();

// (Tùy bạn) Có thể bật Swagger mọi môi trường trong giai đoạn dev
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GiaPha API v1");
    c.RoutePrefix = "swagger"; // => http://localhost:xxxx/swagger
});

// Nếu dev cert/https gây phiền, tạm tắt trong lúc dựng API:
app.UseHttpsRedirection();  // có thể comment nếu profile chỉ có http
app.UseDeveloperExceptionPage();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
