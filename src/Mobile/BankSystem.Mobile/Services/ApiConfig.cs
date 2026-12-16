
using Microsoft.Maui.Devices;

namespace BankSystem.Mobile.Services;

public static class ApiConfig
{
    public const string DevHostMachineIp = "10.0.0.157";
    public const int DevPort = 5147;

    public static string BaseUrl
    {
        get
        {
            if (DeviceInfo.DeviceType == DeviceType.Virtual)
                return $"http://10.0.2.2:{DevPort}/";

            return $"http://{DevHostMachineIp}:{DevPort}/";
        }
    }
}
