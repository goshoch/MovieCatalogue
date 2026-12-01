using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.Data.Entities
{
    public class User : IdentityUser<Guid>
    {
        [Required]
        [StringLength(30)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string LastName { get; set; } = string.Empty;

        [ForeignKey("Director")]
        public int? DirectorId { get; set; }
        public Director? Director { get; set; }

        [ForeignKey("Viewer")]
        public int? ViewerId { get; set; }
        public Viewer? Viewer { get; set; }
    }
}
