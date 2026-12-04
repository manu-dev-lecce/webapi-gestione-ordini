using AutoMapper;
using GestioneOrdini.BL;
using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.BL.Services;
using GestioneOrdini.DL.Interfaces;
using GestioneOrdini.DL.Repositories;
using GestioneOrdini.Models;
using GestioneOrdini.Models.Dto.Auth;
using GestioneOrdini.Models.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProgettoAPI.Models.Configurations;
using System.Text;



var builder = WebApplication.CreateBuilder(args);

var jwtSection = builder.Configuration.GetSection("JwtConfiguration");
var jwtConfiguration = jwtSection.Get<JwtConfiguration>();

// Registra un repository generico JSON (3 parametri generici)
builder.Services.AddScoped(typeof(IGenericJsonRepository<,,>), typeof(JsonRepository<,,>));

#region Swagger configuration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ITS - Progetto API", Version = "v1" });

    var securitySchema = new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", securitySchema);

    var filePath = Path.Combine(AppContext.BaseDirectory, "TemplateAPI.xml");
    //c.IncludeXmlComments(filePath);

    var securityRequirement = new OpenApiSecurityRequirement
    {
        { securitySchema, new[] { "Bearer" } }
    };

    c.AddSecurityRequirement(securityRequirement);
    /*c.OperationFilter<AuthResponsesOperationFilter>();
    c.OperationFilter<AssignContentTypeFilter>();
    c.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();
    c.AddEnumsWithValuesFixFilters();
    c.EnableAnnotations();*/
});
#endregion




builder.Services
    .AddAuthentication(auth =>
    {
        auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtConfiguration?.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtConfiguration?.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtConfiguration!.Key)),
            ValidateLifetime = true,

        };
    });

builder.Services.Configure<JwtConfiguration>(jwtSection);

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
var mapperConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new MappingProfile());
}, loggerFactory: new LoggerFactory());
IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

// Add services to the container.

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IGenericJsonRepository<User, UserReadDto, UserCreateDto>, JsonRepository<User, UserReadDto, UserCreateDto>>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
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