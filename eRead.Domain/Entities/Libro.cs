using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eRead.Domain.Entities
{
    [Table("libro")]
    public class Libro
    {
        [Key]
        public int id_libro { get; set; }
        public string titulo { get; set; }

        public int id_autor { get; set; }
        public Autor autor { get; set; } // referencia simple, no ICollection

        public int id_categoria { get; set; }
        public Categoria categoria { get; set; } // referencia simple, no ICollection

        public DateOnly fecha_publicacion { get; set; }
        public bool disponible { get; set; }
    }

}
