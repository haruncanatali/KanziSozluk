namespace KanziSozluk.Api.Configs
{
    public static class CorsConfig
    {
        public static void AddCustomCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("myclients", builder =>
                {
                    builder.WithOrigins(
                            "http://127.0.0.1:5500", // SignalR test endpoint
                            "http://localhost:5173" // Dev admin-ui endpoint
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }
    }
}
