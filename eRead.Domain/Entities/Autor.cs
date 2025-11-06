using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eRead.Domain.Entities
{
    [Table("autor")]
    public class Autor
    {
        [Key]
        public int id_autor { get; set; }
        public string nombre { get; set; }
        public string nacionalidad { get; set; }
    }
}
