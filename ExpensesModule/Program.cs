using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using ExpensesModule.Data;
using ExpensesModule.Models;
using ExpensesModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ExpensesDbContext>(options =>
    options.UseSqlite("Data Source=expenses.db"));

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ExpensesDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "Nagawa",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "Nagawa",
            RoleClaimType = ClaimTypes.Role,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "NagawaSecretKey2026VeryLongAndSecure1234567890"))
        };
    });

builder.Services.AddScoped<AuthService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("NagawaPolicy", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpensesDbContext>();

    try { db.Database.ExecuteSqlRaw("ALTER TABLE Expenses ADD COLUMN UserEmail TEXT;"); } catch { }
    try { db.Database.ExecuteSqlRaw("ALTER TABLE Expenses ADD COLUMN UserId TEXT;"); } catch { }
    try { db.Database.ExecuteSqlRaw("UPDATE Expenses SET UserEmail = 'skim0654@gmail.com' WHERE UserEmail IS NULL;"); } catch { }

    try { db.Database.ExecuteSqlRaw("ALTER TABLE AspNetUsers ADD COLUMN IsBanned INTEGER NOT NULL DEFAULT 0;"); } catch { }

    var auth = scope.ServiceProvider.GetRequiredService<AuthService>();
    await auth.SeedAdminAsync();
}

app.UseCors("NagawaPolicy");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();