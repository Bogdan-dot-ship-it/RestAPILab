using Domain.RepairOrders;

namespace Domain.RepairParts;

public class RepairPart
{
    public RepairPartId Id { get; }
    public RepairOrderId RepairOrderId { get; private set; }
    public string Name { get; private set; }
    public string PartNumber { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private RepairPart(
        RepairPartId id,
        RepairOrderId repairOrderId,
        string name,
        string partNumber,
        int quantity,
        decimal unitPrice)
        => (Id, RepairOrderId, Name, PartNumber, Quantity, UnitPrice)
            = (id, repairOrderId, name, partNumber, quantity, unitPrice);

    public static RepairPart New(
        RepairPartId id,
        RepairOrderId repairOrderId,
        string name,
        string partNumber,
        int quantity,
        decimal unitPrice)
        => new(id, repairOrderId, name, partNumber, quantity, unitPrice);

    public void UpdateDetails(string name, string partNumber, int quantity, decimal unitPrice)
        => (Name, PartNumber, Quantity, UnitPrice) = (name, partNumber, quantity, unitPrice);
}