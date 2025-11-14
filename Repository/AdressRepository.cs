using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PersonInfoSystem.Models;

namespace PersonInfoSystem.Repository;

public class AdressRepository : ICRUD<Adress>
{
    private readonly string connectionString = "Server=localhost;Database=MyPlaygroundDB;UID=sa;PWD=NewStrongPassword123!;TrustServerCertificate=True;";
    public void Add(Adress adress)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string insertQuery = "INSERT INTO Adress(CityId,AdressName, ZipCode) VALUES(@CityId, @AdressName, @ZipCode)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@CityId", adress.CityId);
                    insertCmd.Parameters.AddWithValue("@AdressName", adress.AdressName);
                    insertCmd.Parameters.AddWithValue("@ZipCode", adress.ZipCode);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public List<Adress> GetAll()
    {
        List<Adress> alladresies = new List<Adress>();
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT * FROM ADRESS";
                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int adressId = (int)reader["AdressId"];
                            int cityId = (int)reader["CityId"];
                            string adressName = (string)reader["AdressName"];
                            string zipCode = (string)reader["ZipCode"];
                            Adress adress = new Adress(adressId, cityId, adressName, zipCode);
                            alladresies.Add(adress);
                        }
                    }
                }
            }
            return alladresies;
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public Adress? GetById(int id)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string selectByIdQuery = "SELECT * FROM Adress WHERE AdressId = @AdressId";
                using (SqlCommand selectCmd = new SqlCommand(selectByIdQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@AdressId", id);
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Adress adress = new Adress(
                                (int)reader["AdressId"],
                                (int)reader["CityId"],
                                (string)reader["AdressName"],
                                (string)reader["ZipCode"]
                            );
                            return adress;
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

    public void Update(Adress adress)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string updateQuery = "UPDATE Adress SET CityId = @CityId, AdressName = @AdressName, ZipCode = @ZipCode WHERE AdressId = @AdressId";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@AdressId", adress.AdressId);
                    updateCmd.Parameters.AddWithValue("@CityId", adress.CityId);
                    updateCmd.Parameters.AddWithValue("@AdressName", adress.AdressName);
                    updateCmd.Parameters.AddWithValue("@ZipCode", adress.ZipCode);
                    updateCmd.ExecuteNonQuery();

                }
            }
        }
        catch (SqlException ex)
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

                string deleteFromPersonAdress = "DELETE FROM PersonAdress WHERE AdressId = @AdressId";
                using (SqlCommand deletePACommand = new SqlCommand(deleteFromPersonAdress, conn))
                {
                    deletePACommand.Parameters.AddWithValue("@AdressId", id);
                    deletePACommand.ExecuteNonQuery();
                }
                
                string deleteQuery = "DELETE FROM Adress WHERE AdressId = @AdressId";
                using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, conn))
                {
                    deleteCommand.Parameters.AddWithValue("@AdressId", id);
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