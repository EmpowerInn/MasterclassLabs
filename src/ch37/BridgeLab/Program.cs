new Report(new TextRenderer()).Show();
interface IRenderer { void Render(string text); }
class TextRenderer : IRenderer {
 public void Render(string text) => Console.WriteLine(text);
}
class Report(IRenderer renderer) {
 public void Show() => renderer.Render("Report");
}
