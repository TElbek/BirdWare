using BirdWare.Domain.Utilities;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BirdWare.Domain.Entities
{
    public class FigurKoordinat
    {
        public long Id { get; set; }
        public long FigurId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [JsonIgnore] public virtual Figur? Figur { get; set; }

        [JsonIgnore]
        [NotMapped]
        public Coordinate Coordinate => CoordinateFacade.CoordinateFactory(Latitude, Longitude);

        public FigurKoordinat()
        {
            Figur = new Figur();
        }

    }
}
