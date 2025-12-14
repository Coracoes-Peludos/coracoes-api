using System.Text;
using System.Text.Json.Serialization;

using CoracoesPeludos.Classes;
using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Auth;
using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.File.Cloudinary;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Classes.Ong.Coordenador;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.SocialMedia;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Shared.Mapping;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// Garante que o IWebHostEnvironment está disponível

var builder = WebApplication.CreateBuilder(args);

var myAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;
    });
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILoggedUserService, LoggedUserService>();

// DbContext
builder.Services.AddDbContext<CoracoesPeludosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Integrations
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings"));

// Handlers
builder.Services.AddScoped<AddressHandler>();
builder.Services.AddScoped<AdopterHandler>();
builder.Services.AddScoped<AnimalHandler>();
builder.Services.AddScoped<FileHandler>();
builder.Services.AddScoped<OngHandler>();
builder.Services.AddScoped<PhoneHandler>();
builder.Services.AddScoped<SocialMediaHandler>();
builder.Services.AddScoped<LostFoundAnimalHandler>();
builder.Services.AddScoped<Userhandler>();

// Repositories via interfaces
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAdopterRepository, AdopterRepository>();
builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<IFileRepository, FileRepository>();
builder.Services.AddScoped<IOngRepository, OngRepository>();
builder.Services.AddScoped<IPhoneRepository, PhoneRepository>();
builder.Services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICoordenadorRepository, CoordenadorRepository>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILostFoundAnimalRepository, LostFoundAnimalRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<GmailApiEmailService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

//AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<OngProfile>();
    cfg.AddProfile<AnimalProfile>();
    cfg.AddProfile<LostFoundProfile>();
    cfg.AddProfile<UserProfile>();
});

//Oauth
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? ""))
        };
    })
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Google:ClientId"] ?? "";
        options.ClientSecret = builder.Configuration["Google:ClientSecret"] ?? "";
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("*")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddDataProtection()
    .PersistKeysToDbContext<CoracoesPeludosDbContext>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CoracoesPeludosDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(myAllowSpecificOrigins);
app.UseAuthorization();
app.MapControllers();
app.Run();
