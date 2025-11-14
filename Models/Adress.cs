using System;

namespace PersonInfoSystem.Models;
public class Adress
{
    public int? AdressId { get; set; } = null;
    public int CityId { get; set; }
    public string AdressName { get; set; }
    public string ZipCode { get; set; }

    public Adress(int adressId, int cityid, string adressName, string zipCode)
    {
        this.AdressId = adressId;
        this.CityId = cityid;
        this.AdressName = adressName;
        this.ZipCode = zipCode;
    }
    public Adress(int cityid, string adressName,string zipCode)
    {
        this.CityId = cityid;
        this.AdressName = adressName;
        this.ZipCode = zipCode;
    }



    public override string ToString()
    {
        return $"Adress Id - {this.AdressId} City Id - {this.CityId} AdressName - {this.AdressName} ZipCode - {this.ZipCode}";
    }

    
}