using System.Data;
using Microsoft.Data.SqlClient;

string cs = "Server=tcp:<server>.database.windows.net,1433;Database=HotelDb;" +
            "Authentication=Active Directory Default;Encrypt=True;";

await using var conn = new SqlConnection(cs);
await conn.OpenAsync();

const string sql = """
    SELECT g.Name, r.RoomNumber
    FROM Guests g
    JOIN Reservations b ON b.GuestId = g.GuestId
    JOIN ReservationRooms br ON br.ReservationId = b.ReservationId
    JOIN Rooms r ON r.RoomId = br.RoomId
    WHERE g.GuestId = @guestId
    ORDER BY r.RoomId;
    """;

await using var cmd = new SqlCommand(sql, conn);
cmd.Parameters.Add("@guestId", SqlDbType.Int).Value = 1;

await using var reader = await cmd.ExecuteReaderAsync();
while (await reader.ReadAsync())
    Console.WriteLine($"{reader.GetString(0)}, {reader.GetString(1)}");
