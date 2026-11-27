new Booking().Reserve();
class Inventory { public void Hold() => Console.WriteLine("Held"); }
class Booking {
 public void Reserve() => new Inventory().Hold();
}
