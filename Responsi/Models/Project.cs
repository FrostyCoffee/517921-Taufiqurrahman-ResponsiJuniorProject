using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Responsi.Models
{
    public class Project
    {
        public int IdProyek { get; set; }
        public string NamaProyek { get; set; }
        public string Client { get; set; }
        public decimal Budget { get; set; }

        public override string ToString() => NamaProyek;
    }
}
