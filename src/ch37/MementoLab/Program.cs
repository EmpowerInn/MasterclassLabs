var doc = new Doc { Text = "Before" };
var saved = doc.Save(); doc.Text = "After"; doc.Restore(saved);
Console.WriteLine(doc.Text);
record Snapshot(string Text);
class Doc {
 public string Text { get; set; } = "";
 public Snapshot Save() => new(Text);
 public void Restore(Snapshot s) => Text = s.Text;
}
