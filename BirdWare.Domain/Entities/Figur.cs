using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BirdWare.Domain.Entities
{
    public class Figur
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Id { get; set; }
        public string Navn { get; set; } = string.Empty;
        public Polygon? Polygon { get; set; }

        public virtual ICollection<FigurKoordinat> FigurKoordinater { get; set; }

        public Figur()
        {
            FigurKoordinater = [];
        }
    }
}
