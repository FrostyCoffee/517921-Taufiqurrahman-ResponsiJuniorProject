namespace Responsi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupBoxDev;
        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.TextBox txtNamaDev;
        private System.Windows.Forms.Label labelProyek;
        private System.Windows.Forms.ComboBox cmbProyek;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox cmbStatus;

        private System.Windows.Forms.GroupBox groupBoxStats;
        private System.Windows.Forms.Label labelFitur;
        private System.Windows.Forms.NumericUpDown numFitur;
        private System.Windows.Forms.Label labelBug;
        private System.Windows.Forms.NumericUpDown numBug;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.DataGridView dgvDeveloper;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelTitle = new System.Windows.Forms.Label();

            this.groupBoxDev = new System.Windows.Forms.GroupBox();
            this.labelNama = new System.Windows.Forms.Label();
            this.txtNamaDev = new System.Windows.Forms.TextBox();
            this.labelProyek = new System.Windows.Forms.Label();
            this.cmbProyek = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();

            this.groupBoxStats = new System.Windows.Forms.GroupBox();
            this.labelFitur = new System.Windows.Forms.Label();
            this.numFitur = new System.Windows.Forms.NumericUpDown();
            this.labelBug = new System.Windows.Forms.Label();
            this.numBug = new System.Windows.Forms.NumericUpDown();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            this.dgvDeveloper = new System.Windows.Forms.DataGridView();

            // Form
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Text = "Developer Team Performance Tracker";

            // labelTitle
            this.labelTitle.AutoSize = true;
            this.labelTitle.Text = "Developer Team Performance Tracker";
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(200, 12);

            // groupBoxDev
            this.groupBoxDev.Text = "Data Developer";
            this.groupBoxDev.Location = new System.Drawing.Point(12, 45);
            this.groupBoxDev.Size = new System.Drawing.Size(735, 120);

            // labelNama
            this.labelNama.Text = "Nama Developer:";
            this.labelNama.Location = new System.Drawing.Point(12, 30);
            this.labelNama.AutoSize = true;

            // txtNamaDev
            this.txtNamaDev.Location = new System.Drawing.Point(130, 27);
            this.txtNamaDev.Size = new System.Drawing.Size(220, 23);
            this.txtNamaDev.Name = "txtNamaDev";

            // labelProyek
            this.labelProyek.Text = "Pilih Proyek:";
            this.labelProyek.Location = new System.Drawing.Point(380, 30);
            this.labelProyek.AutoSize = true;

            // cmbProyek
            this.cmbProyek.Location = new System.Drawing.Point(460, 27);
            this.cmbProyek.Size = new System.Drawing.Size(250, 23);
            this.cmbProyek.Name = "cmbProyek";
            this.cmbProyek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // labelStatus
            this.labelStatus.Text = "Status Kontrak:";
            this.labelStatus.Location = new System.Drawing.Point(12, 70);
            this.labelStatus.AutoSize = true;

            // cmbStatus
            this.cmbStatus.Location = new System.Drawing.Point(130, 67);
            this.cmbStatus.Size = new System.Drawing.Size(150, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // groupBoxStats
            this.groupBoxStats.Text = "Performance";
            this.groupBoxStats.Location = new System.Drawing.Point(12, 175);
            this.groupBoxStats.Size = new System.Drawing.Size(735, 80);

            // labelFitur
            this.labelFitur.Text = "Fitur Selesai:";
            this.labelFitur.Location = new System.Drawing.Point(12, 30);
            this.labelFitur.AutoSize = true;

            // numFitur
            this.numFitur.Location = new System.Drawing.Point(120, 28);
            this.numFitur.Size = new System.Drawing.Size(100, 23);
            this.numFitur.Minimum = 0;
            this.numFitur.Maximum = 1000000;
            this.numFitur.Name = "numFitur";

            // labelBug
            this.labelBug.Text = "Jumlah Bug:";
            this.labelBug.Location = new System.Drawing.Point(260, 30);
            this.labelBug.AutoSize = true;

            // numBug
            this.numBug.Location = new System.Drawing.Point(350, 28);
            this.numBug.Size = new System.Drawing.Size(100, 23);
            this.numBug.Minimum = 0;
            this.numBug.Maximum = 1000000;
            this.numBug.Name = "numBug";

            // Buttons
            this.btnAdd.Text = "Insert";
            this.btnAdd.Location = new System.Drawing.Point(180, 270);
            this.btnAdd.Size = new System.Drawing.Size(80, 28);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.Text = "Update";
            this.btnEdit.Location = new System.Drawing.Point(300, 270);
            this.btnEdit.Size = new System.Drawing.Size(80, 28);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Enabled = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(420, 270);
            this.btnDelete.Size = new System.Drawing.Size(80, 28);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // DataGridView
            this.dgvDeveloper.Location = new System.Drawing.Point(12, 310);
            this.dgvDeveloper.Size = new System.Drawing.Size(735, 200);
            this.dgvDeveloper.Name = "dgvDeveloper";

            // Add controls to containers
            this.groupBoxDev.Controls.Add(this.labelNama);
            this.groupBoxDev.Controls.Add(this.txtNamaDev);
            this.groupBoxDev.Controls.Add(this.labelProyek);
            this.groupBoxDev.Controls.Add(this.cmbProyek);
            this.groupBoxDev.Controls.Add(this.labelStatus);
            this.groupBoxDev.Controls.Add(this.cmbStatus);

            this.groupBoxStats.Controls.Add(this.labelFitur);
            this.groupBoxStats.Controls.Add(this.numFitur);
            this.groupBoxStats.Controls.Add(this.labelBug);
            this.groupBoxStats.Controls.Add(this.numBug);

            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.groupBoxDev);
            this.Controls.Add(this.groupBoxStats);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvDeveloper);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
