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
builder.Services.AddCustomCors();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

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

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();

var app = builder.Build();
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

app.UseSerilogRequestLogging();
app.UseHttpLogging();
app.UseSwagger();
app.UseSwaggerUI();
app.MigrateDatabase();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("myclients");
app.UseMiddleware<LoggingMiddleware>();
app.UseWebSockets();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

app.MapHub<UserHub>("/userHub"); // endpoint: /userHub

app.Run();