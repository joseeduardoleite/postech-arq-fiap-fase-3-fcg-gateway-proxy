var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapReverseProxy(proxyPipeline =>
{
    proxyPipeline.Use((context, next) =>
    {
        Console.WriteLine($"Proxying request: {context.Request.Path}");
        return next();
    });
});

app.Run("http://0.0.0.0:5000");