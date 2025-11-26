namespace AutoGarage.Models
{
    public class Vehicle
    {
        private int _vehicleId;
        private int _ownerId;
        private string? _description;
        private string _licensePlate;


        public int VehicleId 
        { 
            get => _vehicleId; 
            set 
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(_vehicleId));

                _vehicleId = value;
            }
        }
        public int OwnerId 
        { 
            get => _ownerId;
            set 
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(_ownerId));

                _ownerId = value;
            }
        }
        public string? Description 
        { 
            get => _description; 
            set => _description = value;
        }
        public string LicensePlate 
        { 
            get => _licensePlate; 
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException(nameof(_licensePlate));

                _licensePlate = value;
            }
        }

        public Vehicle(int vehicleId, int ownerId, string? description, string licensePlate)
        {
            VehicleId = vehicleId;
            OwnerId = ownerId;
            Description = description;
            LicensePlate = licensePlate;
        }


    }
}
