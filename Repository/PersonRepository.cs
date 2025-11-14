using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using PersonInfoSystem.Models;

namespace PersonInfoSystem.Repository;
    public class PersonRepository : ICRUD<Person>
    {
        private readonly string connectionString = "Server=localhost;Database=MyPlaygroundDB;UID=sa;PWD=NewStrongPassword123!;TrustServerCertificate=True;";

        public void Add(Person person)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(this.connectionString))
                {
                    conn.Open();
                string insertQuery = "INSERT INTO Person ([Name], Surname, Mail, NationalID, Gender, PhoneNumber, DateOfBirth) VALUES (@Name,@Surname,@Mail,@NationalID,@Gender, @PhoneNumber,@DateOfBirth)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Name", person.Name);
                        insertCmd.Parameters.AddWithValue("@Surname", person.Surname);
                        insertCmd.Parameters.AddWithValue("@Mail", person.Mail);
                        insertCmd.Parameters.AddWithValue("@NationalID", person.NationalID);
                        insertCmd.Parameters.AddWithValue("@Gender", person.Gender);
                        insertCmd.Parameters.AddWithValue("@PhoneNumber", person.PhoneNumber);
                        insertCmd.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth);

                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public List<Person> GetAll()
        {
            List<Person> allPersons = new List<Person>();

            try
            {
                using (SqlConnection conn = new SqlConnection(this.connectionString))
                {
                    conn.Open();
                    string selectQuery = "SELECT * FROM Person";

                    using (SqlCommand selectCommand = new SqlCommand(selectQuery, conn))
                    {
                        using (SqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = (int)reader["Id"];
                                string name = (string)reader["Name"];
                                string surname = (string)reader["Surname"];
                                int age = (int)reader["Age"];
                                string mail = (string)reader["Mail"];
                                string nationalID = (string)reader["NationalID"];
                                string gender = (string)reader["Gender"];
                                string phoneNumber = (string)reader["PhoneNumber"];
                                DateTime dateOfBirth = (DateTime)reader["DateOfBirth"];

                                Person person = new Person(id, name, surname, age, mail, nationalID, gender, phoneNumber, dateOfBirth);
                                allPersons.Add(person);
                            }
                        }
                    }
                }

                return allPersons;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public Person? GetById(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(this.connectionString))
                {
                    conn.Open();

                    string selectByIdQuery = "SELECT * FROM Person WHERE Id = @Id";
                    using (SqlCommand selectCommand = new SqlCommand(selectByIdQuery, conn))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", id);
                        using (SqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Person person = new Person(
                                    (int)reader["Id"],
                                    (string)reader["Name"],
                                    (string)reader["Surname"],
                                    (int)reader["Age"],
                                    (string)reader["Mail"],
                                    (string)reader["NationalID"],
                                    (string)reader["Gender"],
                                    (string)reader["PhoneNumber"],
                                    (DateTime)reader["DateOfBirth"]
                                );

                                return person;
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

        public void Update(Person person)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(this.connectionString))
                {
                    conn.Open();
                    string updateQuery = @"UPDATE Person SET 
                        [Name] = @Name, 
                        Surname = @Surname, 
                        Age = @Age, 
                        Mail = @Mail, 
                        NationalID = @NationalID, 
                        Gender = @Gender, 
                        PhoneNumber = @PhoneNumber, 
                        DateOfBirth = @DateOfBirth 
                        WHERE Id = @Id";

                    using (SqlCommand updateCommand = new SqlCommand(updateQuery, conn))
                    {
                        updateCommand.Parameters.AddWithValue("@Id", person.Id);
                        updateCommand.Parameters.AddWithValue("@Name", person.Name);
                        updateCommand.Parameters.AddWithValue("@Surname", person.Surname);
                        updateCommand.Parameters.AddWithValue("@Age", person.Age);
                        updateCommand.Parameters.AddWithValue("@Mail", person.Mail);
                        updateCommand.Parameters.AddWithValue("@NationalID", person.NationalID);
                        updateCommand.Parameters.AddWithValue("@Gender", person.Gender);
                        updateCommand.Parameters.AddWithValue("@PhoneNumber", person.PhoneNumber);
                        updateCommand.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth);

                        updateCommand.ExecuteNonQuery();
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
                    
                    string deleteFromPersonAdress = "DELETE FROM PersonAdress WHERE PersonId = @PersonId";
                    using (SqlCommand deletePACommand = new SqlCommand(deleteFromPersonAdress, conn))
                    {
                        deletePACommand.Parameters.AddWithValue("@PersonId", id);
                        deletePACommand.ExecuteNonQuery();
                    }
                    
                    string deleteQuery = "DELETE FROM Person WHERE Id = @Id";
                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, conn))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", id);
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
