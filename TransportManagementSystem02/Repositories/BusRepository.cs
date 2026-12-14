using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TransportManagementSystem02.Models;
using TransportManagementSystem02.Utilities;

namespace TransportManagementSystem02.Repositories
{
    public class BusRepository
    {
        private readonly string _connectionString =
            @"Server=localhost\SQLEXPRESS;Database=TransportManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Bus> GetAllBuses()
        {
            List<Bus> buses = new List<Bus>();

            try
            {
                string query = "SELECT BusId, BusNumber, RouteName, TotalSeats, AvailableSeats, Status FROM Buses;";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            buses.Add(new Bus
                            {
                                BusId = reader.GetInt32(0),
                                BusNumber = reader.GetString(1),
                                RouteName = reader.GetString(2),
                                TotalSeats = reader.GetInt32(3),
                                AvailableSeats = reader.GetInt32(4),
                                Status = reader.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"GetAllBuses Error: {ex.Message} | {ex.StackTrace}");
            }

            return buses;
        }

        public bool AddBus(Bus bus)
        {
            try
            {
                string query = @"
                    INSERT INTO Buses (BusNumber, RouteName, TotalSeats, AvailableSeats, Status)
                    VALUES (@BusNumber, @RouteName, @TotalSeats, @AvailableSeats, @Status);";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BusNumber", bus.BusNumber);
                    cmd.Parameters.AddWithValue("@RouteName", bus.RouteName);
                    cmd.Parameters.AddWithValue("@TotalSeats", bus.TotalSeats);
                    cmd.Parameters.AddWithValue("@AvailableSeats", bus.AvailableSeats);
                    cmd.Parameters.AddWithValue("@Status", bus.Status);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"AddBus Error: {ex.Message} | {ex.StackTrace}");
                return false;
            }
        }

        public bool UpdateBus(Bus bus)
        {
            try
            {
                string query = @"
                    UPDATE Buses
                    SET BusNumber = @BusNumber,
                        RouteName = @RouteName,
                        TotalSeats = @TotalSeats,
                        AvailableSeats = @AvailableSeats,
                        Status = @Status
                    WHERE BusId = @BusId;";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BusId", bus.BusId);
                    cmd.Parameters.AddWithValue("@BusNumber", bus.BusNumber);
                    cmd.Parameters.AddWithValue("@RouteName", bus.RouteName);
                    cmd.Parameters.AddWithValue("@TotalSeats", bus.TotalSeats);
                    cmd.Parameters.AddWithValue("@AvailableSeats", bus.AvailableSeats);
                    cmd.Parameters.AddWithValue("@Status", bus.Status);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"UpdateBus Error: {ex.Message} | {ex.StackTrace}");
                return false;
            }
        }

        public bool DeleteBus(int busId)
        {
            try
            {
                string query = "DELETE FROM Buses WHERE BusId = @BusId;";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BusId", busId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"DeleteBus Error: {ex.Message} | {ex.StackTrace}");
                return false;
            }
        }
    }
}
