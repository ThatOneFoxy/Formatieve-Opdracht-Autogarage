using AutoGarage.Models;

namespace AutoGarage.Interfaces
{
    public interface ICarOwnerRepository
    {
        public bool CreateOwner(string name);

        public bool DeleteOwner(int ownerId);

        public bool UpdateOwner(CarOwner carOwner);

        public string? GetOwnerNameById(int ownerId);

        public List<CarOwner> GetCarOwners();
    }
}
