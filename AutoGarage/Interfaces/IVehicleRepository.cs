using AutoGarage.Models;

namespace AutoGarage.Interfaces
{
    public interface IVehicleRepository
    {
        public bool CreateNewCar(Vehicle vehicle);

        public bool UpdateCar(Vehicle vehicle);

        public bool DeleteVehicle(int vehicleId);

        public Vehicle GetVehicleByVehicleId(int vehicleId); 

        public List<Vehicle> GetVehiclesByOwnerId(int ownerId);

    }
}
