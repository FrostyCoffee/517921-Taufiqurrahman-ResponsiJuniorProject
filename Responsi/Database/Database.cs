using Npgsql;
using Responsi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Responsi.Database
{
    public class Database
    {
        private readonly string _connString;

        public Database(string connString)
        {
            _connString = connString;
        }

        private NpgsqlConnection GetConn() => new NpgsqlConnection(_connString);

        // Read join developers + projects (for grid)
        public List<(int idDev, string namaDev, string status, string namaProyek, int fitur, int bug)> GetAllDeveloperViews()
        {
            var list = new List<(int, string, string, string, int, int)>();
            using var conn = GetConn();
            conn.Open();

            string sql = @"
            SELECT d.id_dev, d.nama_dev, d.status_kontrak, p.nama_proyek, d.fitur_selesai, d.jumlah_bug
            FROM developer d
            LEFT JOIN proyek p ON d.id_proyek = p.id_proyek
            ORDER BY d.id_dev;
        ";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? "(No Project)" : reader.GetString(3),
                    reader.GetInt32(4),
                    reader.GetInt32(5)
                ));
            }
            return list;
        }

        // Get projects for combobox
        public List<Project> GetProjects()
        {
            var list = new List<Project>();
            using var conn = GetConn();
            conn.Open();
            string sql = "SELECT id_proyek, nama_proyek, client, budget FROM proyek ORDER BY id_proyek;";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Project
                {
                    IdProyek = reader.GetInt32(0),
                    NamaProyek = reader.GetString(1),
                    Client = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Budget = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3)
                });
            }
            return list;
        }

        // CRUD: Insert Developer
        public void InsertDeveloper(Developer dev)
        {
            using var conn = GetConn();
            conn.Open();
            string sql = @"INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
                       VALUES (@idProyek, @nama, @status, @fitur, @bug);";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("idProyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("nama", dev.NamaDev);
            cmd.Parameters.AddWithValue("status", dev.StatusKontrak);
            cmd.Parameters.AddWithValue("fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("bug", dev.JumlahBug);
            cmd.ExecuteNonQuery();
        }

        // Update Developer
        public void UpdateDeveloper(Developer dev)
        {
            using var conn = GetConn();
            conn.Open();
            string sql = @"UPDATE developer SET id_proyek=@idProyek, nama_dev=@nama, status_kontrak=@status, fitur_selesai=@fitur, jumlah_bug=@bug
                       WHERE id_dev=@id;";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("idProyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("nama", dev.NamaDev);
            cmd.Parameters.AddWithValue("status", dev.StatusKontrak);
            cmd.Parameters.AddWithValue("fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("bug", dev.JumlahBug);
            cmd.Parameters.AddWithValue("id", dev.IdDev);
            cmd.ExecuteNonQuery();
        }

        // Delete Developer
        public void DeleteDeveloper(int idDev)
        {
            using var conn = GetConn();
            conn.Open();
            string sql = "DELETE FROM developer WHERE id_dev=@id;";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", idDev);
            cmd.ExecuteNonQuery();
        }

        // Get single developer by id (optional)
        public Developer GetDeveloperById(int id)
        {
            using var conn = GetConn();
            conn.Open();
            string sql = "SELECT id_dev, id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug FROM developer WHERE id_dev=@id;";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            int idDev = r.GetInt32(0);
            int idProyek = r.GetInt32(1);
            string nama = r.GetString(2);
            string status = r.GetString(3);
            int fitur = r.GetInt32(4);
            int bug = r.GetInt32(5);

            if (status.ToLower() == "fulltime" || status.ToLower() == "full_time")
                return new FullTimeDeveloper(idDev, nama, fitur, bug, idProyek);
            else
                return new FreelanceDeveloper(idDev, nama, fitur, bug, idProyek);
        }
    }
}
