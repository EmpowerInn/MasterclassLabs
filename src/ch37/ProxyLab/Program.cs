new Proxy(new Real()).Read();
interface IData { void Read(); }
class Real : IData { public void Read() => Console.WriteLine("Data"); }
class Proxy(IData inner) : IData {
 public void Read() { Console.WriteLine("Audit"); inner.Read(); }
}
