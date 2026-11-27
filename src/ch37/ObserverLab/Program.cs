var subject = new Subject();
subject.Changed += s => Console.WriteLine(s);
subject.Publish("Updated");
class Subject {
 public event Action<string>? Changed;
 public void Publish(string s) => Changed?.Invoke(s);
}
