ICommand c = new Save(); c.Execute();
interface ICommand { void Execute(); }
class Save : ICommand {
 public void Execute() => Console.WriteLine("Saved");
}
