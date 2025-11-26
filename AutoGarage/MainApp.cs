using AutoGarage.DAL.Repositories;
using AutoGarage.Models;

namespace AutoGarage
{
    public class MainApp
    {
        static void Main(string[] args)
        {
            CarOwnerRepository ownerRepo = new CarOwnerRepository();
            VehicleRepository vehicleRepo = new VehicleRepository();

            while (true)
            {
                Console.WriteLine("1. Voeg eigenaar toe");
                Console.WriteLine("2. Voeg auto toe");
                Console.WriteLine("3. Voeg bedrijfswagen toe");
                Console.WriteLine("4. Verwijder voertuig");
                Console.WriteLine("5. Toon eigenaren en voertuigen");
                Console.WriteLine("6. Bewerk Kentekenplaat");
                Console.WriteLine("0. Afsluiten");
                Console.Write("Kies een optie: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Naam eigenaar: ");
                        string ownerName = Console.ReadLine()!;
                        if (ownerRepo.CreateOwner(ownerName))
                            Console.WriteLine("Eigenaar toegevoegd!");
                        else
                            Console.WriteLine("Kon eigenaar niet toevoegen.");
                        break;

                    case "2":
                        AddVehicle(vehicleRepo, isCommercial: false);
                        break;

                    case "3":
                        AddVehicle(vehicleRepo, isCommercial: true);
                        break;

                    case "4":
                        Console.Write("VehicleId: ");
                        int vehicleToDeleteId = int.Parse(Console.ReadLine()!);
                        if (vehicleRepo.DeleteVehicle(vehicleToDeleteId))
                            Console.WriteLine("Voertuig verwijderd!");
                        else
                            Console.WriteLine("Kon voertuig niet verwijderen.");
                        break;

                    case "5":
                        ShowOwnersAndVehicles(ownerRepo, vehicleRepo);
                        break;

                    case "6":
                        UpdateLicensePlate(vehicleRepo);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Ongeldige optie!");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void AddVehicle(VehicleRepository vehicleRepo, bool isCommercial)
        {
            Console.Write("OwnerId: ");
            int ownerId = int.Parse(Console.ReadLine()!);

            string licensePlate;
            while (true)
            {
                Console.Write("Kenteken: ");
                licensePlate = Console.ReadLine()!;
                if (!IsValidLicensePlate(licensePlate, isCommercial))
                    Console.WriteLine("Ongeldig kenteken! Probeer opnieuw.");
                else
                    break;
            }

            Console.Write("Beschrijving: ");
            string? description = Console.ReadLine();

            if (isCommercial)
            {
                Console.Write("Trekgewicht: ");
                int towingWeight = int.Parse(Console.ReadLine()!);
                CommercialVehicle commercialVehicle = new CommercialVehicle(0, ownerId, description, licensePlate, towingWeight);
                if (vehicleRepo.CreateNewCar(commercialVehicle))
                    Console.WriteLine("Bedrijfswagen toegevoegd!");
                else
                    Console.WriteLine("Kon bedrijfswagen niet toevoegen.");
            }
            else
            {
                Vehicle car = new Vehicle(0, ownerId, description, licensePlate);
                if (vehicleRepo.CreateNewCar(car))
                    Console.WriteLine("Auto toegevoegd!");
                else
                    Console.WriteLine("Kon auto niet toevoegen.");
            }
        }

        private static bool IsValidLicensePlate(string plate, bool isCommercial)
        {
            if (plate.Length != 8)
                return false;

            int dashCount = plate.Count(c => c == '-');
            if (dashCount != 2)
                return false;

            if (isCommercial && !plate.StartsWith("V"))
                return false;

            return true;
        }

        private static void ShowOwnersAndVehicles(CarOwnerRepository ownerRepo, VehicleRepository vehicleRepo)
        {
            List<CarOwner> owners = ownerRepo.GetCarOwners();
            foreach (var o in owners)
            {
                Console.WriteLine($"OwnerId: {o.OwnerId}, Naam: {o.Name}");
                List<Vehicle> vehicles = vehicleRepo.GetVehiclesByOwnerId(o.OwnerId);
                foreach (var v in vehicles)
                {
                    string type = v is CommercialVehicle ? "Bedrijfswagen" : "Auto";
                    Console.WriteLine($"  {type} - VehicleId: {v.VehicleId}, Kenteken: {v.LicensePlate}, Beschrijving: {v.Description}");
                }
            }
        }

        private static void UpdateLicensePlate(VehicleRepository vehicleRepo)
        {
            Console.Write("VehicleId: ");
            int VehicleId = int.Parse(Console.ReadLine()!);

            Vehicle vehicle = vehicleRepo.GetVehicleByVehicleId(VehicleId);
            bool isCommercial = vehicle.LicensePlate.StartsWith("V");

            string licensePlate;
            while (true)
            {
                Console.Write("Kenteken: ");
                licensePlate = Console.ReadLine()!;
                if (!IsValidLicensePlate(licensePlate, isCommercial))
                    Console.WriteLine("Ongeldig kenteken! Probeer opnieuw.");
                else
                    break;
            }
            vehicle.LicensePlate = licensePlate;

            vehicleRepo.UpdateCar(vehicle);
        }
    }
}
