var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => {
    o.IdleTimeout = TimeSpan.FromMinutes(20);
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});
var app = builder.Build();
app.UseSession();
app.MapGet("/api/visits", (HttpContext ctx) => {
    int count = ctx.Session.GetInt32("visits") ?? 0;
    ctx.Session.SetInt32("visits", ++count);
    return Results.Ok(new { visits = count });
});
app.Run();
