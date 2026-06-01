using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class ModelRepository : IModelRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public ModelRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public List<FashionModelDto> GetAll()
        {
            var models = new List<FashionModelDto>();

            string query = @"
                SELECT
                    fm.Id,
                    fm.ModelNumber,
                    fm.Name,
                    fm.RecommendedFabricId,
                    f.Name AS RecommendedFabricName,
                    fm.FabricConsumption,
                    fm.SewingPrice,
                    fm.TotalPrice,
                    fm.Description
                FROM FashionModels fm
                INNER JOIN Fabrics f ON f.Id = fm.RecommendedFabricId
                ORDER BY fm.Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        models.Add(MapModel(reader));
                    }
                }
            }

            return models;
        }

        public FashionModelDto GetById(int id)
        {
            string query = @"
                SELECT
                    fm.Id,
                    fm.ModelNumber,
                    fm.Name,
                    fm.RecommendedFabricId,
                    f.Name AS RecommendedFabricName,
                    fm.FabricConsumption,
                    fm.SewingPrice,
                    fm.TotalPrice,
                    fm.Description
                FROM FashionModels fm
                INNER JOIN Fabrics f ON f.Id = fm.RecommendedFabricId
                WHERE fm.Id = @Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapModel(reader);
                    }
                }
            }

            return null;
        }

        public void Add(FashionModelDto model)
        {
            string query = @"
                INSERT INTO FashionModels
                    (ModelNumber, Name, RecommendedFabricId, FabricConsumption, SewingPrice, TotalPrice, Description)
                VALUES
                    (@ModelNumber, @Name, @RecommendedFabricId, @FabricConsumption, @SewingPrice, @TotalPrice, @Description)";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                FillModelParameters(command, model);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(FashionModelDto model)
        {
            string query = @"
                UPDATE FashionModels
                SET
                    ModelNumber = @ModelNumber,
                    Name = @Name,
                    RecommendedFabricId = @RecommendedFabricId,
                    FabricConsumption = @FabricConsumption,
                    SewingPrice = @SewingPrice,
                    TotalPrice = @TotalPrice,
                    Description = @Description
                WHERE Id = @Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", model.Id);
                FillModelParameters(command, model);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string query = @"
                DELETE FROM FashionModels
                WHERE Id = @Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private FashionModelDto MapModel(SqlDataReader reader)
        {
            return new FashionModelDto
            {
                Id = Convert.ToInt32(reader["Id"]),
                ModelNumber = reader["ModelNumber"].ToString(),
                Name = reader["Name"].ToString(),
                RecommendedFabricId = Convert.ToInt32(reader["RecommendedFabricId"]),
                RecommendedFabricName = reader["RecommendedFabricName"].ToString(),
                FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"]),
                SewingPrice = Convert.ToDecimal(reader["SewingPrice"]),
                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                Description = reader["Description"] == DBNull.Value
                    ? string.Empty
                    : reader["Description"].ToString()
            };
        }

        private void FillModelParameters(SqlCommand command, FashionModelDto model)
        {
            command.Parameters.AddWithValue("@ModelNumber", model.ModelNumber);
            command.Parameters.AddWithValue("@Name", model.Name);
            command.Parameters.AddWithValue("@RecommendedFabricId", model.RecommendedFabricId);
            command.Parameters.AddWithValue("@FabricConsumption", model.FabricConsumption);
            command.Parameters.AddWithValue("@SewingPrice", model.SewingPrice);
            command.Parameters.AddWithValue("@TotalPrice", model.TotalPrice);
            command.Parameters.AddWithValue(
                "@Description",
                string.IsNullOrWhiteSpace(model.Description)
                    ? (object)DBNull.Value
                    : model.Description);
        }
    }
}