using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Responsi.Models
{
    public class FullTimeDeveloper : Developer
    {
        // contoh: gaji dasar + bonus per fitur - penalti per bug
        public decimal BaseSalary { get; set; } = 5000000m; // contoh default

        public FullTimeDeveloper() { }

        public FullTimeDeveloper(int id, string nama, int fitur, int bug, int idProyek)
            : base(id, nama, "fulltime", fitur, bug, idProyek) { }

        public override decimal CalculateSalary()
        {
            decimal bonus = 20000m * FiturSelesai;
            decimal penalti = 5000m * JumlahBug;
            return BaseSalary + bonus - penalti;
        }
    }
}
