using BirdWare.Domain.Utilities;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;

namespace BirdWare.Domain.Entities
{
    public class PolygonKoordinat
    {
        public long Id { get; set; }
        public long PolygonId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public virtual Polygon Polygon { get; set; }

        [NotMapped]
        public Coordinate Coordinate => CoordinateFacade.CoordinateFactory(Latitude, Longitude);

        public PolygonKoordinat()
        {
            Polygon = new Polygon();
        }

    }
}
