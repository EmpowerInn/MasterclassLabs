foreach(var n in new Rooms().All()) Console.WriteLine(n);
class Rooms {
 public IEnumerable<int> All() { yield return 101; yield return 102; }
}
