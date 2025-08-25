using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FlightBookAPI.Models.Flights
{
    public class Feature
    {
        [Key]
        public int Id { get; set; }
        public bool Meal { get; set; } = false;
        public bool Wifi { get; set; } = false;
        public bool Video { get; set; } = false;
        public bool Usb { get; set; } = false;


        [JsonIgnore]
        public int AirplaneId { get; set; }
        [ForeignKey("AirplaneId")]
        public virtual Airplane Airplane { get; set; }

    }
}
