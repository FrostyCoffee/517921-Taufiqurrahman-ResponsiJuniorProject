using System;
using System.Linq;
using System.Windows.Forms;
using Responsi.Database;
using Responsi.Models;

namespace Responsi
{
    public partial class Form1 : Form
    {
        private Database.Database _db;
        private int? _editingId = null;

        public Form1()
        {
            InitializeComponent();

            string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=Responsi";
            _db = new Database.Database(connectionString);

            InitForm();
        }

        private void InitForm()
        {
            SetupGrid();
            LoadProjects();

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("fulltime");
            cmbStatus.Items.Add("freelance");
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

            LoadGrid();
        }


        private void SetupGrid()
        {
            dgvDeveloper.AutoGenerateColumns = false;
            dgvDeveloper.Columns.Clear();

            dgvDeveloper.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "idDev",
                Visible = false
            });

            dgvDeveloper.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNama",
                HeaderText = "Nama Developer",
                DataPropertyName = "namaDev",
                Width = 200
            });

            dgvDeveloper.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                DataPropertyName = "status",
                Width = 120
            });

            dgvDeveloper.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProyek",
                HeaderText = "Proyek",
                DataPropertyName = "namaProyek",
                Width = 200
            });

            dgvDeveloper.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFitur",
                HeaderText = "Fitur Selesai",
                DataPropertyName = "fitur",
                Width = 90
            });

            dgvDeveloper.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBug",
                HeaderText = "Bug",
                DataPropertyName = "bug",
                Width = 80
            });

            dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeveloper.MultiSelect = false;
            dgvDeveloper.ReadOnly = true;
            dgvDeveloper.CellClick += DgvDeveloper_CellClick;
        }

        private void LoadProjects()
        {
            var projects = _db.GetProjects();
            cmbProyek.DataSource = projects;
            cmbProyek.DisplayMember = "NamaProyek";
            cmbProyek.ValueMember = "IdProyek";
        }

        private void LoadGrid()
        {
            var data = _db.GetAllDeveloperViews();
            var list = data.Select(d => new
            {
                idDev = d.idDev,
                namaDev = d.namaDev,
                status = d.status,
                namaProyek = d.namaProyek,
                fitur = d.fitur,
                bug = d.bug
            }).ToList();

            dgvDeveloper.DataSource = list;
            ClearInput();
        }

        private void ClearInput()
        {
            txtNamaDev.Text = "";

            if (cmbProyek.Items.Count > 0)
                cmbProyek.SelectedIndex = 0;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;
            else
                cmbStatus.Text = ""; // fallback (opsional)

            numFitur.Value = 0;
            numBug.Value = 0;
            _editingId = null;

            btnAdd.Enabled = true;
            btnEdit.Enabled = false;
        }


        private void DgvDeveloper_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDeveloper.Rows[e.RowIndex];
            if (row == null) return;
            if (row.Cells["colId"].Value == null) return;

            int id = Convert.ToInt32(row.Cells["colId"].Value);
            PopulateInputFromId(id);
        }

        private void PopulateInputFromId(int id)
        {
            var dev = _db.GetDeveloperById(id);
            if (dev == null) return;

            _editingId = dev.IdDev;
            txtNamaDev.Text = dev.NamaDev;
            // pilih proyek di combobox
            try
            {
                cmbProyek.SelectedValue = dev.IdProyek;
            }
            catch { /* ignore if not found */ }

            // status
            if (!string.IsNullOrEmpty(dev.StatusKontrak))
            {
                int idx = cmbStatus.Items.IndexOf(dev.StatusKontrak.ToLower());
                if (idx >= 0) cmbStatus.SelectedIndex = idx;
                else cmbStatus.Text = dev.StatusKontrak;
            }

            numFitur.Value = dev.FiturSelesai;
            numBug.Value = dev.JumlahBug;

            btnAdd.Enabled = false;
            btnEdit.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int idProyek = (cmbProyek.SelectedValue != null) ? (int)cmbProyek.SelectedValue : 0;
            string nama = txtNamaDev.Text.Trim();
            string status = cmbStatus.Text.Trim().ToLower();
            int fitur = (int)numFitur.Value;
            int bug = (int)numBug.Value;

            Developer dev;
            if (status.StartsWith("full"))
            {
                dev = new FullTimeDeveloper
                {
                    NamaDev = nama,
                    IdProyek = idProyek,
                    StatusKontrak = "fulltime",
                    FiturSelesai = fitur,
                    JumlahBug = bug
                };
            }
            else
            {
                dev = new FreelanceDeveloper
                {
                    NamaDev = nama,
                    IdProyek = idProyek,
                    StatusKontrak = "freelance",
                    FiturSelesai = fitur,
                    JumlahBug = bug
                };
            }

            _db.InsertDeveloper(dev);
            LoadGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_editingId == null)
            {
                MessageBox.Show("Pilih item yang akan diupdate dari tabel.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput()) return;

            int idProyek = (cmbProyek.SelectedValue != null) ? (int)cmbProyek.SelectedValue : 0;
            string nama = txtNamaDev.Text.Trim();
            string status = cmbStatus.Text.Trim().ToLower();
            int fitur = (int)numFitur.Value;
            int bug = (int)numBug.Value;

            Developer dev;
            if (status.StartsWith("full"))
            {
                dev = new FullTimeDeveloper
                {
                    IdDev = _editingId.Value,
                    NamaDev = nama,
                    IdProyek = idProyek,
                    StatusKontrak = "fulltime",
                    FiturSelesai = fitur,
                    JumlahBug = bug
                };
            }
            else
            {
                dev = new FreelanceDeveloper
                {
                    IdDev = _editingId.Value,
                    NamaDev = nama,
                    IdProyek = idProyek,
                    StatusKontrak = "freelance",
                    FiturSelesai = fitur,
                    JumlahBug = bug
                };
            }

            _db.UpdateDeveloper(dev);
            LoadGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDeveloper.CurrentRow == null)
            {
                MessageBox.Show("Pilih data dulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvDeveloper.CurrentRow.Cells["colId"].Value);
            var ans = MessageBox.Show("Hapus developer ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans == DialogResult.Yes)
            {
                _db.DeleteDeveloper(id);
                LoadGrid();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNamaDev.Text))
            {
                MessageBox.Show("Nama developer harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProyek.SelectedValue == null)
            {
                MessageBox.Show("Pilih proyek.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numFitur.Value < 0 || numBug.Value < 0)
            {
                MessageBox.Show("Fitur dan bug harus >= 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
