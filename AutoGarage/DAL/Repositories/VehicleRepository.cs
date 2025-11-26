using AutoGarage.CustomExcep;
using AutoGarage.Interfaces;
using AutoGarage.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoGarage.DAL.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly DatabaseMgr manager = new();

        public bool CreateNewCar(Vehicle vehicle)
        {
            const string query = @"INSERT INTO Vehicle (OwnerId, Description, LicensePlate, TowingWeight) 
                                    VALUES (@OwnerId, @Description, @LicensePlate, @TowingWeight)";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@OwnerId", vehicle.OwnerId);
                cmd.Parameters.AddWithValue("@Description", (object?)vehicle.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LicensePlate", vehicle.LicensePlate);

                cmd.Parameters.AddWithValue("@TowingWeight", vehicle is CommercialVehicle CV 
                                                                    ? CV.TowingWeight 
                                                                    : DBNull.Value
                );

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

        public bool UpdateCar(Vehicle vehicle)
        {
            const string query = @"UPDATE Vehicle 
                                   SET OwnerId = @OwnerId, 
                                       Description = @Description, 
                                       LicensePlate = @LicensePlate, 
                                       TowingWeight = @TowingWeight
                                   WHERE VehicleId = @VehicleId";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@VehicleId", vehicle.VehicleId);
                cmd.Parameters.AddWithValue("@OwnerId", vehicle.OwnerId);
                cmd.Parameters.AddWithValue("@Description", (object?)vehicle.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LicensePlate", vehicle.LicensePlate);

                cmd.Parameters.AddWithValue("@TowingWeight", vehicle is CommercialVehicle CV
                                                    ? CV.TowingWeight
                                                    : 0
                );  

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
        public bool DeleteVehicle(int vehicleId)
        {
            const string query = "DELETE FROM Vehicle WHERE VehicleId = @VehicleId";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.AddWithValue("@VehicleId", vehicleId);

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

        public Vehicle GetVehicleByVehicleId(int vehicleId)
        {
            const string query = @"SELECT VehicleId, OwnerId, Description, LicensePlate, TowingWeight
                                   FROM Vehicle 
                                   WHERE VehicleId = @VehicleId";

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;

                manager.OpenConx();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int id = reader.GetInt32(reader.GetOrdinal("VehicleId"));
                    int ownerId = reader.GetInt32(reader.GetOrdinal("OwnerId"));
                    string? description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Description"));
                    string licensePlate = reader.GetString(reader.GetOrdinal("LicensePlate"));

                    manager.CloseConx();

                    return new Vehicle(id, ownerId, description, licensePlate);
                }

                manager.CloseConx();

                throw new KeyNotFoundException($"Vehicle with ID {vehicleId} not found");
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }

        public List<Vehicle> GetVehiclesByOwnerId(int ownerId)
        {
            const string query = @"SELECT VehicleId, OwnerId, Description, LicensePlate 
                                   FROM Vehicle 
                                   WHERE OwnerId = @OwnerId";

            var vehicles = new List<Vehicle>();

            try
            {
                SqlCommand cmd = new SqlCommand(query, manager.ObtainConnection());

                cmd.Parameters.Add("@OwnerId", SqlDbType.Int).Value = ownerId;

                manager.OpenConx();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(reader.GetOrdinal("VehicleId"));
                    string? description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Description"));
                    string licensePlate = reader.GetString(reader.GetOrdinal("LicensePlate"));

                    vehicles.Add(new Vehicle(id, ownerId, description, licensePlate));
                }

                manager.CloseConx();

                return vehicles;
            }
            catch (SqlException)
            {
                throw new DataAccessExeception();
            }
        }
    }
}