var hub = new Hub();
hub.Receive("A", "Hello");
class Hub {
 public void Receive(string sender,string msg) =>
  Console.WriteLine(sender + ": " + msg);
}
