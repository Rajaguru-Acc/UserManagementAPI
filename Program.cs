using System.Text;
using Microsoft.IdentityModel.Tokens;
using UserManagementAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// In-memory user repository
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();

// JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"];
if (string.IsNullOrEmpty(jwtKey))
{
    throw new InvalidOperationException("JWT Key is not configured. Set Jwt:Key in appsettings.json.");
}
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme = "Bearer";
}).AddJwtBearer("Bearer", options =>
{
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = signingKey
    };
});

builder.Services.AddAuthorization();

// Return validation errors as RFC7807 ProblemDetails JSON
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var pd = new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(context.ModelState)
        {
            Type = "https://httpstatuses.com/400",
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest
        };
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(pd)
        {
            ContentTypes = { "application/problem+json" }
        };
    };
});

var app = builder.Build();

// 1) Global exception handling first to catch any errors from downstream middleware/controllers
app.UseMiddleware<UserManagementAPI.Middleware.GlobalExceptionHandlingMiddleware>();

// 2) Validate authentication tokens next so only authenticated requests proceed
app.UseAuthentication();
app.UseAuthorization();

// 3) Logging middleware last (after auth) to record final status codes and responses
app.UseMiddleware<UserManagementAPI.Middleware.SimpleRequestLoggingMiddleware>();
app.UseMiddleware<UserManagementAPI.Middleware.RequestResponseLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authenticate before authorizing
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
