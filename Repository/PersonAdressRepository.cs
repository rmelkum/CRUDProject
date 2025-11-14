using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PersonInfoSystem.Models;

namespace PersonInfoSystem.Repository;
    public class PersonAdressRepository
    {
        private readonly string connectionString = "Server=localhost;Database=MyPlaygroundDB;UID=sa;PWD=NewStrongPassword123!;TrustServerCertificate=True;";

        public void Add(PersonAdress personAdress)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(this.connectionString))
                {
                    conn.Open();
                    string insertQuery = "INSERT INTO PersonAdress (PersonId, AdressId) VALUES (@PersonId, @AdressId)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@PersonId", personAdress.PersonId);
                        insertCmd.Parameters.AddWithValue("@AdressId", personAdress.AdressId);

                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public List<PersonAdress> GetAll()
        {
            List<PersonAdress> allPersonAdresses = new List<PersonAdress>();

        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT * FROM PersonAdress";

                using (SqlCommand selectCommand = new SqlCommand(selectQuery, conn))
                {
                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int personId = (int)reader["PersonId"];
                            int adressId = (int)reader["AdressId"];

                            PersonAdress personAdress = new PersonAdress(personId, adressId);
                            allPersonAdresses.Add(personAdress);
                        }
                    }
                }
            }

            return allPersonAdresses;
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
        }

    public PersonAdress? GetById(int personId, int adressId)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT * FROM PersonAdress WHERE PersonId = @PersonId AND AdressId = @AdressId";

                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonId", personId);
                    cmd.Parameters.AddWithValue("@AdressId", adressId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            PersonAdress personAdress = new PersonAdress(
                                (int)reader["PersonId"],
                                (int)reader["AdressId"]
                            );
                            return personAdress;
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

    public void DeleteById(int personId, int adressId)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                string deleteQuery = "DELETE FROM PersonAdress WHERE PersonId = @PersonId, AdressId = @AdressId";
                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@PersonId", personId);
                    deleteCmd.Parameters.AddWithValue("@AdressId", adressId);
                    deleteCmd.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        
        }

    }