using System;
using var scanner = new SimulatedScanner();
scanner.Open();
scanner.Claim();
scanner.Enable();
scanner.Scanned += value =>
    Console.WriteLine($"Barcode: {value}");
scanner.Read("HOTEL-104");
scanner.Read("HOTEL-205");
scanner.Disable();
scanner.Release();
sealed class SimulatedScanner : IDisposable
{
    private bool opened, claimed, enabled;
    public event Action<string>? Scanned;
    public void Open() => opened = true;
    public void Claim()
    {
        if (!opened) throw new InvalidOperationException();
        claimed = true;
    }
    public void Enable()
    {
        if (!claimed) throw new InvalidOperationException();
        enabled = true;
    }
    public void Read(string value)
    {
        if (!enabled) throw new InvalidOperationException();
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Empty barcode");
        Scanned?.Invoke(value);
    }
    public void Disable() => enabled = false;
    public void Release() { Disable(); claimed = false; }
    public void Dispose() { Release(); opened = false; }
}
