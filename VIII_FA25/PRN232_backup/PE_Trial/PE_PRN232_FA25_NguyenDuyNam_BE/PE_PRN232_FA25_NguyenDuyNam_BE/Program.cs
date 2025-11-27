using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OData.ModelBuilder;
using Microsoft.OpenApi.Models;
using PE_PRN232_FA25_NguyenDuyNam_BE.Configuration;
using Repositories;
using Repositories.Models;
using Services;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Drawing.Drawing2D;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// OData EDM Model
var modelBuilder = new ODataConventionModelBuilder();

modelBuilder.EntitySet<BearProfile>("BearProfiles");
modelBuilder.EntitySet<BearType>("BearTypes");

var edmModel = modelBuilder.GetEdmModel();

builder.Services.AddSingleton(edmModel);

// Add services to the container.

builder.Services.AddControllers();



builder.Services.AddDbContext<FA25BearDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ** Add scoped services **
builder.Services.AddScoped<BearProfileRepository>();
builder.Services.AddScoped<BearTypeRepository>();
builder.Services.AddScoped<BearAccountRepository>();
builder.Services.AddScoped<BearProfileService>();
builder.Services.AddScoped<BearTypeService>();
builder.Services.AddScoped<BearAccountService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(option =>
{
    option.DescribeAllParametersInCamelCase();
    option.ResolveConflictingActions(conf => conf.First());

    // Hiển thị tham số OData trên Swagger cho action có [EnableQuery]
    option.OperationFilter<ODataQueryOptionsOperationFilter>();

    option.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="bearer"
                }
            },
            new string[]{}
        }
    });
});

// ** JWT Authentication Configuration **
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.DocExpansion(DocExpansion.None); 
        c.DefaultModelsExpandDepth(-1);        
    });
}

//app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
