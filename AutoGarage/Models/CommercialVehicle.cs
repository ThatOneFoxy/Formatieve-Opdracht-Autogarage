namespace AutoGarage.Models
{
    public class CommercialVehicle : Vehicle
    {
        private int _towingWeight;

        public int TowingWeight
        {
            get => _towingWeight;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(_towingWeight));

                _towingWeight = value;
            }
        }

        public CommercialVehicle(int vehicleId, int ownerId, string? description, string licensePlate, int towingWeight) 
            : base(vehicleId, ownerId, description, licensePlate)
        {
            TowingWeight = towingWeight;
        }
    }
}
