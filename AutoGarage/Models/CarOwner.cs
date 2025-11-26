using AutoGarage.DAL.Repositories;


namespace AutoGarage.Models
{
    public class CarOwner
    {
        private int _ownerId;
        private string _name;

        public int OwnerId
        {
            get => _ownerId;
            set 
            {
                if (value is < 0) 
                    throw new ArgumentOutOfRangeException(nameof(_ownerId));

                _ownerId = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException(nameof(_name));

                _name = value;
            }
        }

        public CarOwner(int ownerId, string name) { 
            OwnerId = ownerId;
            Name = name;
        }

        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Name cannot be empty", nameof(newName));

            Name = newName;
        }
    }
}
