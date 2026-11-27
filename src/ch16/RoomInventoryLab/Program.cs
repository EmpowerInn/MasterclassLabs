var rooms = new Dictionary<string, decimal>(
    StringComparer.OrdinalIgnoreCase);
rooms.Add("A101", 125m);
rooms.Add("B202", 150m);
bool added = rooms.TryAdd("a101", 200m);
Console.WriteLine(added);
if (rooms.TryGetValue("A101", out decimal rate))
    Console.WriteLine(rate);
var report = new System.Text.StringBuilder();
foreach (var room in rooms.OrderBy(r => r.Key))
    report.AppendLine($"{room.Key}: {room.Value:F2}");
Console.Write(report.ToString());
