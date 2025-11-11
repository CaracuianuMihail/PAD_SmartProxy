using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Cache.CacheManager;

var builder = WebApplication.CreateBuilder(args);

// Încarcă fișierul ocelot.json
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot().AddCacheManager(x => { x.WithDictionaryHandle(); });

var app = builder.Build();

// ✅ Middleware care interceptează cererea înainte de Ocelot
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/api/car");
        return;
    }

    await next.Invoke();
});

// ✅ După redirect, rulează Ocelot
await app.UseOcelot();

app.Run();
