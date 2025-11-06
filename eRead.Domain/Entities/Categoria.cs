using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eRead.Domain.Entities
{
    [Table("categoria")]
    public class Categoria
    {
        [Key]
        public int id_categoria { get; set; }
        public string nombre { get; set; }
       
    }
}
