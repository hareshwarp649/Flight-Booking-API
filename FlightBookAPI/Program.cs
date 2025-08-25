using System.Text;
using AutoMapper;
using FlightBookAPI.Data;
using FlightBookAPI.Infrastructure.IRepository;
using FlightBookAPI.Infrastructure.Repository;
using FlightBookAPI.Mapper;
using FlightBookAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


// CORS Configuration 
#region CORS
string CorsTxt = "_myCorsText";
builder.Services.AddCors(op =>
{
    op.AddPolicy(CorsTxt, b =>
    {
        b.AllowAnyOrigin();
        b.AllowAnyMethod();
        b.AllowAnyHeader();
    });
});
#endregion


// Context
builder.Services.AddDbContext<FlightBookDbContext>(op =>
    op.UseLazyLoadingProxies()
    .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);


// identity
#region Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 8;

}).AddRoles<IdentityRole>()
.AddDefaultTokenProviders()
.AddEntityFrameworkStores<FlightBookDbContext>();
#endregion


// JWT Configuration
#region JWT
string jwtScheme = "myscheme";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = jwtScheme;
    options.DefaultChallengeScheme = jwtScheme;
    options.DefaultScheme = jwtScheme;
})

    .AddJwtBearer(jwtScheme, options =>
    {
    //var key = builder.Configuration.GetSection("JwtSettings")
    //.GetValue<string>("SecreteKey");

    var key = builder.Configuration["Jwt:Key"];

        var secreteKey=new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key));
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            IssuerSigningKey = secreteKey,
            ValidateIssuerSigningKey = true
        };
    });
#endregion

// Add DI services.
#region Service/Repor (DI)
// Service / unit
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAirlineService, AirlineService>();
builder.Services.AddScoped<IAirplaneService, AirplaneService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IFlightBookingService, FlightBookingService>();
builder.Services.AddScoped<IRoomRepository, RoomsRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IRoomDetailsRepository, RoomDetailsRepository>();
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<IMappers, Mappers>();
builder.Services.AddAutoMapper(typeof(Program));
#endregion

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle


builder.Services.AddEndpointsApiExplorer();


#region SwaggerConfiguration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });

    // Configure Swagger to use the Authorization header for JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid JWT token.",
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
#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsTxt);
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
