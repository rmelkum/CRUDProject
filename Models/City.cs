using System;

namespace PersonInfoSystem.Models;
public class City
{
    public int? CityId { get; set; } = null;
    public int CountryId { get; set; }
    public string CityName { get; set; }
    public long CityPopulation { get; set; }

    public City(int countryId, string cityName, long cityPopulation)
    {
        this.CountryId = countryId;
        this.CityName = cityName;
        this.CityPopulation = cityPopulation;
    }
    public City(int cityId, int countryId, string cityName, long cityPopulation)
    {
        this.CityId = cityId;
        this.CountryId = countryId;
        this.CityName = cityName;
        this.CityPopulation = cityPopulation;
    }



    public override string ToString()
    {
        return $"City Id - {this.CityId} Country Id - {this.CountryId} Name - {this.CityName} Population - {this.CityPopulation}";
    }

    
}