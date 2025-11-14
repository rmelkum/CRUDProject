using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PersonInfoSystem.Models;

namespace PersonInfoSystem.Repository;

public class CityRepository : ICRUD<City>
{
    private readonly string connectionString = "Server=localhost;Database=MyPlaygroundDB;UID=sa;PWD=NewStrongPassword123!;TrustServerCertificate=True;";


    public void Add(City city)
    {

        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string insertQuery = "INSERT INTO City (CountryId, CityName, CityPopulation) VALUES (@CountryId, @CityName, @CityPopulation)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@CountryId", city.CountryId);
                    insertCmd.Parameters.AddWithValue("@CityName", city.CityName);
                    insertCmd.Parameters.AddWithValue("@CityPopulation", city.CityPopulation);
                    insertCmd.ExecuteNonQuery();

                }
            }
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    public List<City> GetAll()
    {
        List<City> allCities = new List<City>();

        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT * FROM City";

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, conn))
                {
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int cityId = (int)reader["CityId"];
                            int countryId = (int)reader["CountryId"];
                            string cityName = (string)reader["CityName"];
                            long cityPopulation = (long)reader["CityPopulation"];

                            City city = new City(cityId, countryId, cityName, cityPopulation);
                            allCities.Add(city);
                        }
                    }
                }
            }
            return allCities;
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
    
    public City? GetById(int id)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                
                string selectByIdQuery = "SELECT * FROM City WHERE CityId = @CityId";
                using (SqlCommand selectCommand = new SqlCommand(selectByIdQuery, conn))
                {
                    selectCommand.Parameters.AddWithValue("@CityId", id);
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            City city = new City(
                            (int)reader["CityId"],
                            (int)reader["CountryId"],
                            (string)reader["CityName"],
                            (long)reader["CityPopulation"]
                        );

                        return city;
                        }
                    }
                    return null;
                }
            }

        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public void Update(City city)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string updateQuery = "UPDATE City SET CountryId = @CountryId, CityName = @CityName, CityPopulation = @CityPopulation WHERE CityId = @CityId;";
                using (SqlCommand updateCommand = new SqlCommand(updateQuery, conn))
                {
                    updateCommand.Parameters.AddWithValue("@CityId", city.CityId);
                    updateCommand.Parameters.AddWithValue("@CountryId", city.CountryId);
                    updateCommand.Parameters.AddWithValue("@CityName", city.CityName);
                    updateCommand.Parameters.AddWithValue("@CityPopulation", city.CityPopulation);
                    updateCommand.ExecuteNonQuery();
                }

            }
        }
        catch(SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void DeleteById(int id)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                
                List<int> adressIds = new List<int>();
                string selectAdressIds = "SELECT AdressId FROM Adress WHERE CityId = @CityId";
                using (SqlCommand selectCmd = new SqlCommand(selectAdressIds, conn))
                {
                    selectCmd.Parameters.AddWithValue("@CityId", id);
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            adressIds.Add((int)reader["AdressId"]);
                        }
                    }
                }

                foreach (int adressId in adressIds)
                {
                    string deletePAQuery = "DELETE FROM PersonAdress WHERE AdressId = @AdressId";
                    using (SqlCommand deleteCmd = new SqlCommand(deletePAQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@AdressId", adressId);
                        deleteCmd.ExecuteNonQuery();
                    }
                }
            
                string deleteFromAdressQuery = "DELETE FROM Adress WHERE CityId = @CityId";
                using (SqlCommand deleteAdressCmd = new SqlCommand(deleteFromAdressQuery, conn))
                {
                    deleteAdressCmd.Parameters.AddWithValue("@CityId", id);
                    deleteAdressCmd.ExecuteNonQuery();
                }

                string deleteFromCityQuery = "DELETE FROM City WHERE CityId = @CityId";
                using (SqlCommand deleteCommand = new SqlCommand(deleteFromCityQuery, conn))
                {
                    deleteCommand.Parameters.AddWithValue("@CityId", id);
                    deleteCommand.ExecuteNonQuery();   
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}