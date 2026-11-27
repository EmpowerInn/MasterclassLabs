Console.WriteLine(new Builder().Add("Room").Add("WiFi").Build());
class Builder {
 readonly List<string> parts = new();
 public Builder Add(string p) { parts.Add(p); return this; }
 public string Build() => string.Join(", ", parts);
}
