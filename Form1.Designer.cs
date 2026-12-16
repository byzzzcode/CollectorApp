namespace CollectorApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            dgvItems = new DataGridView();
            cmbCategory = new ComboBox();
            txtSearch = new TextBox();
            btnAdd = new RJButton();
            btnEdit = new RJButton();
            btnDelete = new RJButton();
            btnBorrow = new RJButton();
            btnReturn = new RJButton();
            panel1 = new Panel();
            panel2 = new Panel();
            lblTitle = new Label();
            lblCategory = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvItems
            // 
            dgvItems.BackgroundColor = SystemColors.InactiveCaptionText;
            dgvItems.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.ControlText;
            dataGridViewCellStyle4.Font = new Font("Bahnschrift Condensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle4.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle4.SelectionBackColor = Color.HotPink;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.InfoText;
            dataGridViewCellStyle5.Font = new Font("Bahnschrift Condensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle5.SelectionBackColor = Color.HotPink;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvItems.DefaultCellStyle = dataGridViewCellStyle5;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.GridColor = Color.HotPink;
            dgvItems.Location = new Point(52, 232);
            dgvItems.Name = "dgvItems";
            dgvItems.RightToLeft = RightToLeft.No;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.SelectionBackColor = Color.HotPink;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 51;
            dgvItems.Size = new Size(740, 305);
            dgvItems.TabIndex = 0;
            dgvItems.CellClick += dgvItems_CellClick;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.Black;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Bahnschrift Condensed", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cmbCategory.ForeColor = Color.HotPink;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.ItemHeight = 40;
            cmbCategory.Location = new Point(3, 3);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(740, 48);
            cmbCategory.TabIndex = 1;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.Black;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Bahnschrift Condensed", 18F, FontStyle.Bold, GraphicsUnit.Point, 238);
            txtSearch.ForeColor = Color.HotPink;
            txtSearch.Location = new Point(3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(736, 37);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.HotPink;
            btnAdd.BackgroundColor = Color.HotPink;
            btnAdd.BorderRadius = 15;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(52, 581);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(131, 50);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Dodaj";
            btnAdd.TextColor = Color.Black;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.HotPink;
            btnEdit.BackgroundColor = Color.HotPink;
            btnEdit.BorderRadius = 15;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(353, 581);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(131, 50);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "Edytuj";
            btnEdit.TextColor = Color.Black;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.HotPink;
            btnDelete.BackgroundColor = Color.HotPink;
            btnDelete.BorderRadius = 15;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(200, 581);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(131, 50);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Usuń";
            btnDelete.TextColor = Color.Black;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.HotPink;
            btnBorrow.BackgroundColor = Color.HotPink;
            btnBorrow.BorderRadius = 15;
            btnBorrow.FlatAppearance.BorderSize = 0;
            btnBorrow.FlatStyle = FlatStyle.Flat;
            btnBorrow.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnBorrow.ForeColor = Color.Black;
            btnBorrow.Location = new Point(510, 581);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(131, 50);
            btnBorrow.TabIndex = 11;
            btnBorrow.Text = "Wypożycz";
            btnBorrow.TextColor = Color.Black;
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.HotPink;
            btnReturn.BackgroundColor = Color.HotPink;
            btnReturn.BorderRadius = 15;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnReturn.ForeColor = Color.Black;
            btnReturn.Location = new Point(661, 581);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(131, 50);
            btnReturn.TabIndex = 12;
            btnReturn.Text = "Zwrot";
            btnReturn.TextColor = Color.Black;
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.HotPink;
            panel1.Controls.Add(txtSearch);
            panel1.Location = new Point(49, 150);
            panel1.Name = "panel1";
            panel1.Size = new Size(743, 44);
            panel1.TabIndex = 13;
            // 
            // panel2
            // 
            panel2.BackColor = Color.HotPink;
            panel2.Controls.Add(cmbCategory);
            panel2.Location = new Point(49, 49);
            panel2.Name = "panel2";
            panel2.Size = new Size(748, 53);
            panel2.TabIndex = 14;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblTitle.ForeColor = Color.HotPink;
            lblTitle.Location = new Point(47, 124);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(42, 24);
            lblTitle.TabIndex = 15;
            lblTitle.Text = "Title";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblCategory.ForeColor = Color.HotPink;
            lblCategory.Location = new Point(49, 26);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(78, 24);
            lblCategory.TabIndex = 16;
            lblCategory.Text = "Category";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InfoText;
            ClientSize = new Size(864, 707);
            Controls.Add(lblCategory);
            Controls.Add(lblTitle);
            Controls.Add(panel1);
            Controls.Add(btnReturn);
            Controls.Add(btnBorrow);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvItems);
            Controls.Add(panel2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvItems;
        private ComboBox cmbCategory;
        private TextBox txtSearch;
        private RJButton btnAdd;
        private RJButton btnEdit;
        private RJButton btnDelete;
        private RJButton btnBorrow;
        private RJButton btnReturn;
        private Panel panel1;
        private Panel panel2;
        private Label lblTitle;
        private Label lblCategory;
    }
}
