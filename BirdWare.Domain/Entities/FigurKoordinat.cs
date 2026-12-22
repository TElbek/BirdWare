using BirdWare.Domain.Utilities;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;

namespace BirdWare.Domain.Entities
{
    public class FigurKoordinat
    {
        public long Id { get; set; }
        public long FigurId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public virtual Figur Polygon { get; set; }

        [NotMapped]
        public Coordinate Coordinate => CoordinateFacade.CoordinateFactory(Latitude, Longitude);

        public FigurKoordinat()
        {
            Polygon = new Figur();
        }

    }
}
