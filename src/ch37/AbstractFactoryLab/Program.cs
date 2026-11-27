IFactory f = new DarkFactory();
Console.WriteLine(f.Button() + " / " + f.Menu());
interface IFactory { string Button(); string Menu(); }
class DarkFactory : IFactory {
 public string Button() => "Dark button";
 public string Menu() => "Dark menu";
}
