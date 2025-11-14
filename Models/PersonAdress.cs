using System;

namespace PersonInfoSystem.Models
{
    public class PersonAdress
    {
        public int PersonId { get; set; }
        public int AdressId { get; set; }

        public PersonAdress(int personId, int adressId)
        {
            PersonId = personId;
            AdressId = adressId;
        }
        public override string ToString()
        {
            return $"PersonId: {PersonId}, AdressId: {AdressId}";
        }
    }
}
