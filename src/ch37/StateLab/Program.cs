var door = new Door(); door.State.Open(door); door.State.Open(door);
interface IState { void Open(Door d); }
class Door { public IState State = new Closed(); }
class Closed : IState {
 public void Open(Door d) {
  d.State = new Opened();
  Console.WriteLine("Opened");
 }
}
class Opened : IState {
 public void Open(Door d) => Console.WriteLine("Already open");
}
