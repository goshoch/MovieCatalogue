using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.Data.Entities
{
    public class ViewerReview
    {
        public int ViewerId { get; set; }
        public Viewer Viewer { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        [Range(0,10)]
        public double Rating { get; set; }

    }
}
