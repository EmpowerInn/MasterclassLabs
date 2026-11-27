new Positive(new Reject()).Handle(-1);
interface IHandler { void Handle(int n); }
class Positive(IHandler next) : IHandler {
 public void Handle(int n) {
  if(n>0) Console.WriteLine("Accepted"); else next.Handle(n);
 }
}
class Reject : IHandler {
 public void Handle(int n) => Console.WriteLine("Rejected");
}
