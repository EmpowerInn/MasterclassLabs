var group = new Group();
group.Items.Add(new Leaf());
Console.WriteLine(group.Total());
interface IItem { int Total(); }
class Leaf : IItem { public int Total() => 5; }
class Group : IItem {
 public List<IItem> Items = new();
 public int Total() => Items.Sum(x => x.Total());
}
