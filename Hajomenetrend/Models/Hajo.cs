using System.ComponentModel.DataAnnotations;

namespace Hajomenetrend.Models
{
    public class Hajo
    {
        [Key]
        public int Id { get; set; }
        public string Jarat {  get; set; }
        public string Honnan { get; set; }
        public string Hova { get; set; }
        public TimeOnly Indul { get; set; }
        public TimeOnly Erkezik { get; set; }
    }
}
