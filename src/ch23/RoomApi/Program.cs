var app = WebApplication.Create(args);
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/api/rooms", () => new[] { new { id = 101 } });
app.Run();
