using System.Reflection;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SecureLoginApi.Models;
using SecureLoginApi.Services;

// Composition root for the minimal auth slice (Task 6.15).
// Middleware order matters: UseAuthentication (who are you? - reads and
// validates the bearer token) must run BEFORE UseAuthorization (may you do
// this? - checks [Authorize]/roles), and both before MapControllers.
var builder = WebApplication.CreateBuilder(args);

// ---- JWT settings + signing key ----------------------------------------
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var keyBytes = string.IsNullOrWhiteSpace(jwt.SigningKey)
    ? RandomNumberGenerator.GetBytes(32) // per-process key: fine for a demo, tokens die on restart
    : Convert.FromBase64String(jwt.SigningKey);
if (keyBytes.Length < 32)
    throw new InvalidOperationException("Jwt:SigningKey must be at least 32 bytes (base64).");
var signingKey = new SymmetricSecurityKey(keyBytes);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.PostConfigure<JwtOptions>(o => o.Key = signingKey);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; // keep "role"/"sub" exactly as issued
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ClockSkew = TimeSpan.FromSeconds(30),
            RoleClaimType = AuthClaims.Role,
            NameClaimType = AuthClaims.Name,
        };
    });
builder.Services.AddAuthorization();

// ---- Users, tokens, data -------------------------------------------------
// Singletons: the stores own in-memory state and the token service is
// stateless and thread-safe. AuthService is Scoped (per request) by convention.
var seedUsers = builder.Configuration.GetSection("SeedUsers").Get<List<User>>() ?? new List<User>();
builder.Services.AddSingleton<IUserStore>(new InMemoryUserStore(seedUsers));
builder.Services.AddSingleton<IStudentRecordStore, StudentRecordStore>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Secure Login API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));

    // Adds the "Authorize" button so a token can be pasted into Swagger UI.
    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
    };
    options.AddSecurityDefinition("Bearer", scheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = Array.Empty<string>() });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
