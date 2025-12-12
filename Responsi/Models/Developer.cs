using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Responsi.Models
{
    public abstract class Developer
    {
        // Encapsulation: private fields + public properties
        private int _id;
        private string _nama;
        private int _fiturSelesai;
        private int _jumlahBug;
        private string _statusKontrak; // "freelance" or "fulltime"
        private int _idProyek;

        public int IdDev { get => _id; set => _id = value; }
        public string NamaDev { get => _nama; set => _nama = value ?? throw new ArgumentNullException(nameof(NamaDev)); }
        public int FiturSelesai { get => _fiturSelesai; set => _fiturSelesai = Math.Max(0, value); } // tidak boleh negatif
        public int JumlahBug { get => _jumlahBug; set => _jumlahBug = Math.Max(0, value); }
        public string StatusKontrak { get => _statusKontrak; set => _statusKontrak = value; }
        public int IdProyek { get => _idProyek; set => _idProyek = value; }

        protected Developer() { }

        protected Developer(int id, string nama, string statusKontrak, int fitur, int bug, int idProyek)
        {
            IdDev = id;
            NamaDev = nama;
            StatusKontrak = statusKontrak;
            FiturSelesai = fitur;
            JumlahBug = bug;
            IdProyek = idProyek;
        }

        // Polimorfisme: setiap jenis developer menghitung gaji berbeda
        public abstract decimal CalculateSalary();

        public override string ToString() => $"{NamaDev} ({StatusKontrak})";
    }
}
