Console.WriteLine(new Add(new Number(2),new Number(3)).Eval());
interface IExpr { int Eval(); }
record Number(int N) : IExpr { public int Eval() => N; }
record Add(IExpr A,IExpr B) : IExpr {
 public int Eval() => A.Eval()+B.Eval();
}
