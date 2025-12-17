using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WeeklyPlanner
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private MaskedTextBox mtxtStartTime;
        private MaskedTextBox mtxtEndTime;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvTasks = new DataGridView();
            Title = new DataGridViewTextBoxColumn();
            Time = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            lblTitle = new Label();
            lblStartTime = new Label();
            lblEndTime = new Label();
            lblDescription = new Label();
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            chkCompleted = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            tabDays = new TabControl();
            tabMonday = new TabPage();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();
            tabPage6 = new TabPage();
            mtxtStartTime = new MaskedTextBox();
            mtxtEndTime = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            tabDays.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.BackgroundColor = Color.FromArgb(20, 24, 30);
            dgvTasks.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 140, 140);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTasks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Columns.AddRange(new DataGridViewColumn[] { Title, Time, Status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 40, 48);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(50, 160, 160);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTasks.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTasks.EnableHeadersVisualStyles = false;
            dgvTasks.GridColor = Color.FromArgb(60, 60, 60);
            dgvTasks.Location = new Point(27, 12);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowHeadersWidth = 51;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(475, 493);
            dgvTasks.TabIndex = 0;
            dgvTasks.SelectionChanged += DgvTasks_SelectionChanged;
            // 
            // Title
            // 
            Title.DataPropertyName = "Title";
            Title.HeaderText = "Title";
            Title.MinimumWidth = 6;
            Title.Name = "Title";
            Title.ReadOnly = true;
            // 
            // Time
            // 
            Time.DataPropertyName = "DisplayTime";
            Time.HeaderText = "Time";
            Time.MinimumWidth = 6;
            Time.Name = "Time";
            Time.ReadOnly = true;
            // 
            // Status
            // 
            Status.DataPropertyName = "StatusText";
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // lblTitle
            // 
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(550, 80);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Title";
            // 
            // lblStartTime
            // 
            lblStartTime.ForeColor = Color.White;
            lblStartTime.Location = new Point(550, 130);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(100, 23);
            lblStartTime.TabIndex = 2;
            lblStartTime.Text = "Start Time (HH:mm)";
            // 
            // lblEndTime
            // 
            lblEndTime.ForeColor = Color.White;
            lblEndTime.Location = new Point(550, 180);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(100, 23);
            lblEndTime.TabIndex = 3;
            lblEndTime.Text = "End Time (HH:mm)";
            // 
            // lblDescription
            // 
            lblDescription.ForeColor = Color.White;
            lblDescription.Location = new Point(550, 230);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(100, 23);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.FromArgb(35, 40, 48);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.ForeColor = Color.White;
            txtTitle.Location = new Point(650, 80);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(200, 27);
            txtTitle.TabIndex = 5;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(35, 40, 48);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(650, 230);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(200, 80);
            txtDescription.TabIndex = 8;
            // 
            // chkCompleted
            // 
            chkCompleted.BackColor = Color.FromArgb(20, 24, 30);
            chkCompleted.ForeColor = Color.White;
            chkCompleted.Location = new Point(650, 320);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(104, 24);
            chkCompleted.TabIndex = 9;
            chkCompleted.Text = "Completed";
            chkCompleted.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 150, 136);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(650, 360);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(200, 35);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(29, 161, 242);
            btnUpdate.Enabled = false;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(650, 400);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(200, 35);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 20, 60);
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(650, 440);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(200, 35);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // tabDays
            // 
            tabDays.Controls.Add(tabMonday);
            tabDays.Controls.Add(tabPage1);
            tabDays.Controls.Add(tabPage2);
            tabDays.Controls.Add(tabPage3);
            tabDays.Controls.Add(tabPage4);
            tabDays.Controls.Add(tabPage5);
            tabDays.Controls.Add(tabPage6);
            tabDays.ForeColor = Color.White;
            tabDays.Location = new Point(526, 12);
            tabDays.Multiline = true;
            tabDays.Name = "tabDays";
            tabDays.SelectedIndex = 0;
            tabDays.Size = new Size(486, 493);
            tabDays.TabIndex = 13;
            tabDays.SelectedIndexChanged += TabDays_SelectedIndexChanged;
            // 
            // tabMonday
            // 
            tabMonday.BackColor = Color.FromArgb(20, 24, 30);
            tabMonday.ForeColor = Color.White;
            tabMonday.Location = new Point(4, 29);
            tabMonday.Name = "tabMonday";
            tabMonday.Size = new Size(492, 460);
            tabMonday.TabIndex = 0;
            tabMonday.Text = "Monday";
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(20, 24, 30);
            tabPage1.ForeColor = Color.White;
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(492, 460);
            tabPage1.TabIndex = 1;
            tabPage1.Text = "Tuesday";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(20, 24, 30);
            tabPage2.ForeColor = Color.White;
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(492, 460);
            tabPage2.TabIndex = 2;
            tabPage2.Text = "Wednesday";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(20, 24, 30);
            tabPage3.ForeColor = Color.White;
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(492, 460);
            tabPage3.TabIndex = 3;
            tabPage3.Text = "Thursday";
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.FromArgb(20, 24, 30);
            tabPage4.ForeColor = Color.White;
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(492, 460);
            tabPage4.TabIndex = 4;
            tabPage4.Text = "Friday";
            // 
            // tabPage5
            // 
            tabPage5.BackColor = Color.FromArgb(20, 24, 30);
            tabPage5.ForeColor = Color.White;
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(492, 460);
            tabPage5.TabIndex = 5;
            tabPage5.Text = "Saturday";
            // 
            // tabPage6
            // 
            tabPage6.BackColor = Color.FromArgb(20, 24, 30);
            tabPage6.ForeColor = Color.White;
            tabPage6.Location = new Point(4, 29);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(492, 460);
            tabPage6.TabIndex = 6;
            tabPage6.Text = "Sunday";
            // 
            // mtxtStartTime
            // 
            mtxtStartTime.BackColor = Color.FromArgb(35, 40, 48);
            mtxtStartTime.ForeColor = Color.White;
            mtxtStartTime.Location = new Point(650, 130);
            mtxtStartTime.Mask = "00:00";
            mtxtStartTime.Name = "mtxtStartTime";
            mtxtStartTime.Size = new Size(200, 27);
            mtxtStartTime.TabIndex = 6;
            mtxtStartTime.ValidatingType = typeof(DateTime);
            // 
            // mtxtEndTime
            // 
            mtxtEndTime.BackColor = Color.FromArgb(35, 40, 48);
            mtxtEndTime.ForeColor = Color.White;
            mtxtEndTime.Location = new Point(650, 180);
            mtxtEndTime.Mask = "00:00";
            mtxtEndTime.Name = "mtxtEndTime";
            mtxtEndTime.Size = new Size(200, 27);
            mtxtEndTime.TabIndex = 7;
            mtxtEndTime.ValidatingType = typeof(DateTime);
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(20, 24, 30);
            ClientSize = new Size(1042, 602);
            Controls.Add(dgvTasks);
            Controls.Add(lblTitle);
            Controls.Add(lblStartTime);
            Controls.Add(lblEndTime);
            Controls.Add(lblDescription);
            Controls.Add(txtTitle);
            Controls.Add(mtxtStartTime);
            Controls.Add(mtxtEndTime);
            Controls.Add(txtDescription);
            Controls.Add(chkCompleted);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(tabDays);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form1";
            Text = "Weekly Planner";
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            tabDays.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTasks;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStartTime; // Changed
        private System.Windows.Forms.Label lblEndTime;   // New
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.CheckBox chkCompleted;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TabControl tabDays;
        private System.Windows.Forms.TabPage tabMonday;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Title;
        private System.Windows.Forms.DataGridViewTextBoxColumn Time; // Stays the same
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
    }
}