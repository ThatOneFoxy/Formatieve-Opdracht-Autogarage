using AutoGarage.CustomExcep;
using AutoGarage.Interfaces;
using AutoGarage.Models;
using Microsoft.Data.SqlClient;

namespace AutoGarage.DAL.Repositories
{
    public class CarOwnerRepository : ICarOwnerRepository
    {
        private readonly DatabaseMgr manager = new();

        public bool CreateOwner(string name)
        {
            const string query = "INSERT INTO CarOwner (Name) VALUES (@Name)";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@Name", name);

                manager.OpenConx();
                int rows = cmd.ExecuteNonQuery();
                manager.CloseConx();

                return rows > 0;
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }

        public bool DeleteOwner(int ownerId)
        {
            const string query = "DELETE FROM CarOwner WHERE OwnerId = @OwnerId";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@OwnerId", ownerId);

                manager.OpenConx();
                int rows = cmd.ExecuteNonQuery();
                manager.CloseConx();

                return rows > 0;
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }

        public bool UpdateOwner(CarOwner carOwner)
        {
            const string query = "UPDATE CarOwner SET Name = @Name WHERE OwnerId = @OwnerId";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@OwnerId", carOwner.OwnerId);
                cmd.Parameters.AddWithValue("@Name", carOwner.Name);

                manager.OpenConx();
                int rows = cmd.ExecuteNonQuery();
                manager.CloseConx();

                return rows > 0;
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }

        public string? GetOwnerNameById(int ownerId)
        {
            const string query = "SELECT Name FROM CarOwner WHERE OwnerId = @OwnerId";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@OwnerId", ownerId);

                manager.OpenConx();
                object? result = cmd.ExecuteScalar();
                manager.CloseConx();

                return result != null && result != DBNull.Value
                    ? result.ToString()
                    : null;
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }

        public List<CarOwner> GetCarOwners()
        {
            const string query = "SELECT OwnerId, Name FROM CarOwner";
            List<CarOwner> carOwners = new List<CarOwner>();

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                manager.OpenConx();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ownerId = reader.GetInt32(reader.GetOrdinal("OwnerId"));
                    string name = reader.GetString(reader.GetOrdinal("Name"));

                    carOwners.Add(new CarOwner(ownerId, name));
                }

                manager.CloseConx();

                return carOwners;
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }
    }
}