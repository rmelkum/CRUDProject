using System;

namespace PersonInfoSystem.Models
{
    public class Person
    {
        public int? Id { get; set; } = null;
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Mail { get; set; }
        public string NationalID { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }

        public Person(int id, string name, string surname, int age, string mail, string nationalID, string gender, string phoneNumber, DateTime dateOfBirth)
        {
            this.Id = id;
            this.Name = name;
            this.Surname = surname;
            this.Age = age;
            this.Mail = mail;
            this.NationalID = nationalID;
            this.Gender = gender;
            this.PhoneNumber = phoneNumber;
            this.DateOfBirth = dateOfBirth;
        }

        public Person(string name, string surname, int age, string mail, string nationalID, string gender, string phoneNumber, DateTime dateOfBirth)
        {
            this.Name = name;
            this.Surname = surname;
            this.Age = age;
            this.Mail = mail;
            this.NationalID = nationalID;
            this.Gender = gender;
            this.PhoneNumber = phoneNumber;
            this.DateOfBirth = dateOfBirth;
        }
        public Person(string name, string surname, string mail, string nationalID, string gender, string phoneNumber, DateTime dateOfBirth)
        {
            this.Name = name;
            this.Surname = surname;
            this.Mail = mail;
            this.NationalID = nationalID;
            this.Gender = gender;
            this.PhoneNumber = phoneNumber;
            this.DateOfBirth = dateOfBirth;
        }

        public override string ToString()
        {
            return $"Id: {this.Id}, Name: {this.Name}, Surname: {this.Surname}, Age: {this.Age}, Mail: {this.Mail}, NationalID: {this.NationalID}, Gender: {this.Gender}, PhoneNumber: {this.PhoneNumber}, DateOfBirth: {this.DateOfBirth:yyyy-MM-dd}";
        }
    }
}
