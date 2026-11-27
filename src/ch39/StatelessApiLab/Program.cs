var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/api/reservation/{id:int}", (int id) =>
    Results.Ok(new { ReservationId = id,
        Customer = "John Smith", Room = 205,
        Status = "Confirmed" }));
app.Run();
