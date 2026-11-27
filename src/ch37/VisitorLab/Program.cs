new Room().Accept(new Printer());
interface IVisitor { void Visit(Room r); }
class Room { public void Accept(IVisitor v) => v.Visit(this); }
class Printer : IVisitor {
 public void Visit(Room r) => Console.WriteLine("Room");
}
