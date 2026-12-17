using System.Text;
using app.Config;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("chưa cấu hình DefaultConnection");
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("chưa cấu hình Jwt");

if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey) || jwtOptions.SecretKey.Length < 32)
{
    throw new InvalidOperationException("Jwt:SecretKey phải có ít nhất 32 ký tự");
}

builder.Services.AddSingleton(new global::app.Connect(connectionString));
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddScoped<global::app.Repo.Register>();
builder.Services.AddScoped<global::app.Services.Register>();
builder.Services.AddScoped<global::app.Repo.Login>();
builder.Services.AddScoped<global::app.Services.Login>();
builder.Services.AddScoped<global::app.Repo.PolicyTypes>();
builder.Services.AddScoped<global::app.Services.PolicyTypes>();
builder.Services.AddScoped<global::app.Repo.Policies>();
builder.Services.AddScoped<global::app.Services.Policies>();
builder.Services.AddScoped<global::app.Repo.Invoices>();
builder.Services.AddScoped<global::app.Services.Invoices>();
builder.Services.AddScoped<global::app.Repo.Payments>();
builder.Services.AddScoped<global::app.Services.Payments>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
