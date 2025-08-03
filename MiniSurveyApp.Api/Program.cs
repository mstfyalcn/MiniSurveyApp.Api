using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Repositories;
using MiniSurveyApp.Service.Interfaces;
using MiniSurveyApp.Service.Services;
using SqlBatis.DataMapper;
using SqlBatis.DataMapper.DependencyInjection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    }); 
 
builder.Services.AddSqlMapper(options => builder.Configuration.GetSection("DB").Bind(options)); 
 
builder.Services.AddScoped<ISurveyRepository, SurveyRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISurveyService, SurveyService>();
builder.Services.AddScoped<IAuthService, AuthService>(); 

var app = builder.Build();
 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
} 
app.UseExceptionHandler("/error"); 
 
app.UseHttpsRedirection();

app.UseAuthentication();  

app.UseAuthorization();

app.MapControllers();

app.Run();
