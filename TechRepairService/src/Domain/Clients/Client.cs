namespace Domain.Clients;

public class Client
{
    public ClientId Id { get; }
    public string FullName { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }

    private Client(ClientId id, string fullName, string phone, string email)
        => (Id, FullName, Phone, Email) = (id, fullName, phone, email);

    public static Client New(ClientId id, string fullName, string phone, string email)
        => new(id, fullName, phone, email);

    public void UpdateDetails(string fullName, string phone, string email)
        => (FullName, Phone, Email) = (fullName, phone, email);
}