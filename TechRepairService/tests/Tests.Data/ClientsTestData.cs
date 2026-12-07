using Domain.Clients;

namespace Tests.Data;

public static class ClientsTestData
{
    public static Client FirstClient() => Client.New(
        ClientId.New(),
        "Ivan Petrenko",
        "+380671112233",
        "ivan.petrenko@example.com");

    public static Client SecondClient() => Client.New(
        ClientId.New(),
        "Olena Kovalenko",
        "+380504445566",
        "olena.kovalenko@example.com");
}