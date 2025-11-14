using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PersonInfoSystem.Models;

namespace PersonInfoSystem.Repository;

public class CountryRepository : ICRUD<Country>
{
    private readonly string connectionString = "Server=localhost;Database=MyPlaygroundDB;UID=sa;PWD=NewStrongPassword123!;TrustServerCertificate=True;";

    public void Add(Country country)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string insertQuery = "INSERT INTO Country (CountryName, CountryContinent, CountryPopulation, CountryCurrency) " +
                                     "VALUES (@CountryName, @CountryContinent, @CountryPopulation, @CountryCurrency)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@CountryName", country.CountryName);
                    insertCmd.Parameters.AddWithValue("@CountryContinent", country.CountryContinent);
                    insertCmd.Parameters.AddWithValue("@CountryPopulation", country.CountryPopulation);
                    insertCmd.Parameters.AddWithValue("@CountryCurrency", country.CountryCurrency);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public List<Country> GetAll()
    {
        List<Country> allCountries = new List<Country>();

        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT * FROM Country";

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, conn))
                {
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int countryId = (int)reader["CountryId"];
                            string countryName = (string)reader["CountryName"];
                            string countryContinent = (string)reader["CountryContinent"];
                            long countryPopulation = (long)reader["CountryPopulation"];
                            string countryCurrency = (string)reader["CountryCurrency"];

                            Country country = new Country(countryId, countryName, countryContinent, countryPopulation, countryCurrency);
                            allCountries.Add(country);
                        }
                    }
                }
            }

            return allCountries;
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public Country? GetById(int id)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();

                string selectByIdQuery = "SELECT * FROM Country WHERE CountryId = @CountryId";
                using (SqlCommand selectCommand = new SqlCommand(selectByIdQuery, conn))
                {
                    selectCommand.Parameters.AddWithValue("@CountryId", id);
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Country country = new Country(
                                (int)reader["CountryId"],
                                (string)reader["CountryName"],
                                (string)reader["CountryContinent"],
                                (long)reader["CountryPopulation"],
                                (string)reader["CountryCurrency"]
                            );
                            return country;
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

    public void Update(Country country)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string updateQuery = "UPDATE Country SET CountryName = @CountryName, CountryContinent = @CountryContinent, CountryPopulation = @CountryPopulation, CountryCurrency = @CountryCurrency WHERE CountryId = @CountryId;";
                using (SqlCommand updateCommand = new SqlCommand(updateQuery, conn))
                {
                    updateCommand.Parameters.AddWithValue("@CountryId", country.CountryId);
                    updateCommand.Parameters.AddWithValue("@CountryName", country.CountryName);
                    updateCommand.Parameters.AddWithValue("@CountryContinent", country.CountryContinent);
                    updateCommand.Parameters.AddWithValue("@CountryPopulation", country.CountryPopulation);
                    updateCommand.Parameters.AddWithValue("@CountryCurrency", country.CountryCurrency);
                    updateCommand.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void DeleteById(int countryId)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();

                List<int> cityIds = new List<int>();
                string selectCityIdsQuery = "SELECT CityId FROM City WHERE CountryId = @CountryId";
                using (SqlCommand selectCityCmd = new SqlCommand(selectCityIdsQuery, conn))
                {
                    selectCityCmd.Parameters.AddWithValue("@CountryId", countryId);
                    using (SqlDataReader reader = selectCityCmd.ExecuteReader())
                    {
                        while (reader.Read())
                            cityIds.Add((int)reader["CityId"]);
                    }
                }

                foreach (int cityId in cityIds)
                {
                    List<int> adressIds = new List<int>();
                    string selectAdressIdsQuery = "SELECT AdressId FROM Adress WHERE CityId = @CityId";
                    using (SqlCommand selectAdressCmd = new SqlCommand(selectAdressIdsQuery, conn))
                    {
                        selectAdressCmd.Parameters.AddWithValue("@CityId", cityId);
                        using (SqlDataReader reader = selectAdressCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                adressIds.Add((int)reader["AdressId"]);                                
                            }
                        }
                    }

                    foreach (int adressId in adressIds)
                    {
                        string deletePersonAdressQuery = "DELETE FROM PersonAdress WHERE AdressId = @AdressId";
                        using (SqlCommand deletePACmd = new SqlCommand(deletePersonAdressQuery, conn))
                        {
                            deletePACmd.Parameters.AddWithValue("@AdressId", adressId);
                            deletePACmd.ExecuteNonQuery();
                        }
                    }

                    string deleteAdressQuery = "DELETE FROM Adress WHERE CityId = @CityId";
                    using (SqlCommand deleteAdressCmd = new SqlCommand(deleteAdressQuery, conn))
                    {
                        deleteAdressCmd.Parameters.AddWithValue("@CityId", cityId);
                        deleteAdressCmd.ExecuteNonQuery();
                    }
                }

                foreach (int cityId in cityIds)
                {
                    string deleteCityQuery = "DELETE FROM City WHERE CityId = @CityId";
                    using (SqlCommand deleteCityCmd = new SqlCommand(deleteCityQuery, conn))
                    {
                        deleteCityCmd.Parameters.AddWithValue("@CityId", cityId);
                        deleteCityCmd.ExecuteNonQuery();
                    }
                }

                string deleteCountryQuery = "DELETE FROM Country WHERE CountryId = @CountryId";
                using (SqlCommand deleteCountryCmd = new SqlCommand(deleteCountryQuery, conn))
                {
                    deleteCountryCmd.Parameters.AddWithValue("@CountryId", countryId);
                    deleteCountryCmd.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

}
