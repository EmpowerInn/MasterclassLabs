Console.WriteLine(ReferenceEquals(Settings.Instance, Settings.Instance));
sealed class Settings {
 public static Settings Instance { get; } = new();
 private Settings() { }
}
