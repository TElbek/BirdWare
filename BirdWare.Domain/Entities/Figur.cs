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

        public virtual ICollection<FigurKoordinat> PolygonKoordinater { get; set; }

        public Figur()
        {
            PolygonKoordinater = [];
        }
    }
}
