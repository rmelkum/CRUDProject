using System;

namespace PersonInfoSystem.Models;

public class Country
{
    public int? CountryId { get; set; } = null;
    public string CountryName { get; set; }
    public string CountryContinent { get; set; }
    public long CountryPopulation { get; set; }
    public string CountryCurrency { get; set; }
    public Country(int countryId, string countryName, string countryContinent, long countryPopulation, string countryCurrency)
    {
        CountryId = countryId;
        CountryName = countryName;
        CountryContinent = countryContinent;
        CountryPopulation = countryPopulation;
        CountryCurrency = countryCurrency;
    }
    public Country(string countryName, string countryContinent, long countryPopulation, string countryCurrency)
    {
        CountryName = countryName;
        CountryContinent = countryContinent;
        CountryPopulation = countryPopulation;
        CountryCurrency = countryCurrency;
    }
    public override string ToString()
    {
        return $"CountryId: {CountryId}, Name: {CountryName}, Continent: {CountryContinent}, Population: {CountryPopulation}, Currency: {CountryCurrency}";
    }
}

