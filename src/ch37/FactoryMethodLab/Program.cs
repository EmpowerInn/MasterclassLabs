Console.WriteLine(new PdfCreator().Create().Name);
interface IReport { string Name { get; } }
class Pdf : IReport { public string Name => "PDF"; }
abstract class Creator { public abstract IReport Create(); }
class PdfCreator : Creator {
 public override IReport Create() => new Pdf();
}
