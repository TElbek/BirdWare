using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BirdWare.Domain.Entities
{
    public class Polygon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Id { get; set; }
        public string Navn { get; set; } = string.Empty;

        public virtual ICollection<PolygonKoordinat> PolygonKoordinater { get; set; }

        public Polygon()
        {
            PolygonKoordinater = [];
        }
    }
}
