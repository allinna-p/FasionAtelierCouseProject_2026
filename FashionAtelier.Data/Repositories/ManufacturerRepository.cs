using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class ManufacturerRepository : IManufacturerRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public ManufacturerRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public List<ManufacturerDto> GetAll()
        {
            var manufacturers = new List<ManufacturerDto>();

            string query = @"
                SELECT Id, Name, Country
                FROM Manufacturers
                ORDER BY Name";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        manufacturers.Add(new ManufacturerDto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Country = reader["Country"] == DBNull.Value
                                ? string.Empty
                                : reader["Country"].ToString()
                        });
                    }
                }
            }

            return manufacturers;
        }

        public void Add(ManufacturerDto manufacturer)
        {
            string query = @"
                INSERT INTO Manufacturers (Name, Country)
                VALUES (@Name, @Country)";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", manufacturer.Name);
                command.Parameters.AddWithValue(
                    "@Country",
                    string.IsNullOrWhiteSpace(manufacturer.Country)
                        ? (object)DBNull.Value
                        : manufacturer.Country);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}