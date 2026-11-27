using System;
using Microsoft.PointOfService;
internal static class Program
{
    static void Main()
    {
        var explorer = new PosExplorer();
        foreach (DeviceInfo device in explorer.GetDevices())
        {
            Console.WriteLine(device.Type + " | " +
                              device.ServiceObjectName);
        }
    }
}
