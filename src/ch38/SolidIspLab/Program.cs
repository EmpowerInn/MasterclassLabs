ICheckIn kiosk = new Kiosk();
kiosk.CheckIn("Room 210");
ICleanRoom staff = new Housekeeping();
staff.Clean("Room 210");
interface ICheckIn { void CheckIn(string room); }
interface ICleanRoom { void Clean(string room); }
class Kiosk : ICheckIn
{
    public void CheckIn(string room) =>
        Console.WriteLine($"Checked in: {room}");
}
class Housekeeping : ICleanRoom
{
    public void Clean(string room) =>
        Console.WriteLine($"Cleaned: {room}");
}
