var a = new Room { Name = "Suite" };
var b = a.Copy();
Console.WriteLine(b.Name);
class Room {
 public string Name { get; set; } = "";
 public Room Copy() => (Room)MemberwiseClone();
}
