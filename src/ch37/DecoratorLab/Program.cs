Console.WriteLine(new Extra(new Basic()).Cost());
interface IService { int Cost(); }
class Basic : IService { public int Cost() => 10; }
class Extra(IService inner) : IService {
 public int Cost() => inner.Cost() + 5;
}
