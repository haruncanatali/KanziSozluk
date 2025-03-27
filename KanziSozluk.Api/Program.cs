using FluentValidation.AspNetCore;
using KanziSozluk.Api.Configs;
using KanziSozluk.Api.Services;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application;
using KanziSozluk.Persistence;
using Microsoft.AspNetCore.HttpLogging;
using Serilog;
using KanziSozluk.Persistence.Tools;
using KanziSozluk.Api.Middlewares;
using KanziSozluk.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddAuthenticationConfig(builder.Configuration);
builder.Services.AddSwaggerConfig();
builder.Services.AddSettingsConfig(builder.Configuration);

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("myclients", builder =>
    {
        builder.WithOrigins("http://127.0.0.1:5500") // SignalR test endpoint
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();

        builder.WithOrigins("http://localhost:5173") // Dev admin-ui endpoint
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


var loggerConfig = SerilogConfig.CreateSerilogLogger(builder.Configuration);
Log.Logger = loggerConfig.CreateLogger();
builder.Host.UseSerilog(Log.Logger);

builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.All;
    logging.RequestHeaders.Add("sec-ch-ua");
    logging.MediaTypeOptions.AddText("application/javascript");
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<IApplicationContext>());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();

var app = builder.Build();
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

app.UseSerilogRequestLogging();
app.UseHttpLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MigrateDatabase();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("myclients");
app.UseMiddleware<LoggingMiddleware>();
app.MapControllers();
app.UseWebSockets();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<UserHub>("/userHub"); // endpoint: /userHub

app.Run();