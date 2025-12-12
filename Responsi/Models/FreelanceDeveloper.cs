using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Responsi.Models
{
    public class FreelanceDeveloper : Developer
    {
        // contoh: bayaran per fitur, tanpa base salary
        public decimal RatePerFeature { get; set; } = 150000m;

        public FreelanceDeveloper() { }

        public FreelanceDeveloper(int id, string nama, int fitur, int bug, int idProyek)
            : base(id, nama, "freelance", fitur, bug, idProyek) { }

        public override decimal CalculateSalary()
        {
            decimal payment = RatePerFeature * FiturSelesai;
            // opsi penalti kecil untuk bug:
            decimal penalti = 2000m * JumlahBug;
            return payment - penalti;
        }
    }

}
