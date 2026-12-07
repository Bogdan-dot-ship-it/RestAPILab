using Domain.Clients;
using Domain.Devices;

namespace Tests.Data;

public static class DevicesTestData
{
    public static Device FirstDevice(ClientId clientId) => Device.New(
        DeviceId.New(),
        clientId,
        "Apple",
        "iPhone 14 Pro",
        "SN-APPLE-1001",
        DeviceCategory.Smartphone);

    public static Device SecondDevice(ClientId clientId) => Device.New(
        DeviceId.New(),
        clientId,
        "Asus",
        "ROG Strix G15",
        "SN-ASUS-2002",
        DeviceCategory.Laptop);
}