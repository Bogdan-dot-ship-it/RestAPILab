using Domain.Technicians;

namespace Tests.Data;

public static class TechniciansTestData
{
    public static Technician FirstTechnician() => Technician.New(
        TechnicianId.New(),
        "Taras Bondarenko",
        "Mobile & Microsoldering",
        isActive: true);

    public static Technician SecondTechnician() => Technician.New(
        TechnicianId.New(),
        "Mykola Savchenko",
        "Laptops & Motherboards",
        isActive: true);
}