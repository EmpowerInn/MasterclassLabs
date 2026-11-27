new Job().Run();
abstract class TaskBase {
 public void Run() { Console.WriteLine("Start"); Work(); }
 protected abstract void Work();
}
class Job : TaskBase {
 protected override void Work() => Console.WriteLine("Work");
}
