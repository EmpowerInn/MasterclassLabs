IPrinter p = new Adapter(new Legacy());
p.Print();
interface IPrinter { void Print(); }
class Legacy { public void Write() => Console.WriteLine("Printed"); }
class Adapter(Legacy legacy) : IPrinter {
 public void Print() => legacy.Write();
}
