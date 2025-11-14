using System;
using System.Security.Authentication;
using Microsoft.Data.SqlClient;
using PersonInfoSystem.Models;
using PersonInfoSystem.Repository;
class Program
{
    static void Main()
    {
        // //CRUD Operation for Adress Table
        // AdressRepository adressRepo = new AdressRepository();
        // //Add Adress
        // Adress adressForAdd = new Adress(101, "Moldovakan 43", "0017");
        // adressRepo.Add(adressForAdd);
        // //Get All Adresses
        // List<Adress> adressies = adressRepo.GetAll();
        // foreach (Adress adress in adressies)
        // {
        //     Console.WriteLine(adress.ToString());
        // }
        // Console.WriteLine();
        // // Get Adress By Id
        // Adress? adress1 = adressRepo.GetById(1002);
        // Console.WriteLine(adress1?.ToString());
        // //Update Adress
        // Adress adressForUpdate = new Adress(1001, 101, "Aram Khachatryan", "0052");
        // adressRepo.Update(adressForUpdate);
        // // Delete Adress By Id
        // adressRepo.DeleteById(1001);

        // //CRUD Operations for City Table
        // CityRepository cityRepo = new CityRepository();
        // // Add City
        // City cityForAdd = new City(11, "Vanadzor", 75000);  // CountryId, CityName, CityPopulation
        // cityRepo.Add(cityForAdd);
        // //Get All Cities
        // List<City> cities = cityRepo.GetAll();
        // foreach (City city in cities)
        // {
        //     Console.WriteLine(city.ToString());
        // }
        // Console.WriteLine();
        // // Get City By Id
        // City? city1 = cityRepo.GetById(101);  // Example: your identity starts at 101
        // Console.WriteLine(city1?.ToString());
        // // Update City
        // City cityForUpdate = new City(101, 11, "Vanadzor", 80000);
        // cityRepo.Update(cityForUpdate);
        // //Delete City By Id
        // cityRepo.DeleteById(101);

        // //CRUD Operations for Country
        // CountryRepository countryRepo = new CountryRepository();
        // //Add Country
        // Country countryForAdd = new Country("Georgia", "Asia", 3800000, "LRI");
        // countryRepo.Add(countryForAdd);
        // //Get All Cities
        // List<Country> allCountries = countryRepo.GetAll();
        // foreach (Country country in allCountries)
        // {
        //     Console.WriteLine(country.ToString());
        // }
        // //Get Country By Id
        // Country? country1 = countryRepo.GetById(13);
        // //Update Country 
        // Country countryForUpdate = new Country(18, "Georgia", "Asia", 3800000, "LRI");
        // countryRepo.Update(countryForUpdate);
        // // Delete Country By Id
        // countryRepo.DeleteById(12);

        //CRUD Operations for Person
        PersonRepository personRepo = new PersonRepository();
        //Add Person
        Person personForAdd = new Person("John","Doe","john.doe@example.com","1234567890","Male","+37477123456",new DateTime(1993, 5, 15));
        personRepo.Add(personForAdd);
        //Get All Person's
        List<Person> allPersons = personRepo.GetAll();
        foreach (Person person in allPersons)
        {
            Console.WriteLine(person.ToString());
        }
        //Get Person By Id
        Person? person1 = personRepo.GetById(3);
        //UpdatePerson
        Person personForUpdate = new Person(10,"John","Smith",32,"john.smith@example.com","12345678911","Male","+37477123456",new DateTime(1992, 5, 15));
        personRepo.Update(personForUpdate);
        //Delete Person By Id
        personRepo.DeleteById(2);
    }
}




