namespace CollectorApp
{
    partial class ItemForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbCategory = new ComboBox();
            txtTitle = new TextBox();
            btnSave = new RJButton();
            btnCancel = new RJButton();
            cmbStatus = new ComboBox();
            cmbType = new ComboBox();
            panel1 = new Panel();
            lblCategory = new Label();
            cmbReleaseYear = new ComboBox();
            cmbRating = new ComboBox();
            cmbForWho = new ComboBox();
            panel2 = new Panel();
            lbTitle = new Label();
            panel3 = new Panel();
            lblGenre = new Label();
            panel4 = new Panel();
            lblAgeRating = new Label();
            panel5 = new Panel();
            lblRating = new Label();
            panel6 = new Panel();
            lblReleaseYear = new Label();
            panel7 = new Panel();
            label1 = new Label();
            lblStatus = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.Black;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            cmbCategory.ForeColor = Color.MediumPurple;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(3, 36);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(535, 36);
            cmbCategory.TabIndex = 0;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.Black;
            txtTitle.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            txtTitle.ForeColor = Color.MediumPurple;
            txtTitle.Location = new Point(3, 32);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(535, 35);
            txtTitle.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.MediumPurple;
            btnSave.BackgroundColor = Color.MediumPurple;
            btnSave.BorderRadius = 15;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Bahnschrift SemiBold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(91, 671);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(231, 63);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.TextColor = Color.Black;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.MediumPurple;
            btnCancel.BackgroundColor = Color.MediumPurple;
            btnCancel.BorderRadius = 15;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(423, 671);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(237, 63);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.TextColor = Color.Black;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = SystemColors.InfoText;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            cmbStatus.ForeColor = Color.MediumPurple;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Available", "Unavailable" });
            cmbStatus.Location = new Point(3, 36);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(535, 36);
            cmbStatus.TabIndex = 6;
            // 
            // cmbType
            // 
            cmbType.BackColor = SystemColors.InactiveCaptionText;
            cmbType.FlatStyle = FlatStyle.Flat;
            cmbType.Font = new Font("Bahnschrift Condensed", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            cmbType.ForeColor = Color.MediumPurple;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "Akcja", "Thriller", "Horror", "Komedia", "Sci-Fi", "Fantasy", "Dramat", "Familijny" });
            cmbType.Location = new Point(3, 32);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(535, 36);
            cmbType.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumPurple;
            panel1.Controls.Add(lblCategory);
            panel1.Controls.Add(cmbCategory);
            panel1.Location = new Point(91, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(569, 75);
            panel1.TabIndex = 8;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Bahnschrift SemiBold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblCategory.Location = new Point(4, 9);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(78, 21);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Category";
            // 
            // cmbReleaseYear
            // 
            cmbReleaseYear.BackColor = Color.Black;
            cmbReleaseYear.FlatStyle = FlatStyle.Flat;
            cmbReleaseYear.Font = new Font("Bahnschrift SemiBold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cmbReleaseYear.ForeColor = Color.MediumPurple;
            cmbReleaseYear.FormattingEnabled = true;
            cmbReleaseYear.Location = new Point(3, 32);
            cmbReleaseYear.Name = "cmbReleaseYear";
            cmbReleaseYear.Size = new Size(535, 36);
            cmbReleaseYear.TabIndex = 10;
            cmbReleaseYear.KeyPress += cmbReleaseYear_KeyPress;
            // 
            // cmbRating
            // 
            cmbRating.BackColor = Color.Black;
            cmbRating.FlatStyle = FlatStyle.Flat;
            cmbRating.Font = new Font("Bahnschrift SemiBold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cmbRating.ForeColor = Color.MediumPurple;
            cmbRating.FormattingEnabled = true;
            cmbRating.Items.AddRange(new object[] { "★", "★★", "★★★", "★★★★", "★★★★★" });
            cmbRating.Location = new Point(3, 32);
            cmbRating.Name = "cmbRating";
            cmbRating.Size = new Size(535, 36);
            cmbRating.TabIndex = 9;
            // 
            // cmbForWho
            // 
            cmbForWho.BackColor = SystemColors.InfoText;
            cmbForWho.Font = new Font("Bahnschrift SemiBold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cmbForWho.ForeColor = Color.MediumPurple;
            cmbForWho.FormattingEnabled = true;
            cmbForWho.Items.AddRange(new object[] { "PG", "7+", "12+", "16+", "18+" });
            cmbForWho.Location = new Point(3, 32);
            cmbForWho.Name = "cmbForWho";
            cmbForWho.Size = new Size(535, 36);
            cmbForWho.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MediumPurple;
            panel2.Controls.Add(lbTitle);
            panel2.Controls.Add(txtTitle);
            panel2.Location = new Point(91, 107);
            panel2.Name = "panel2";
            panel2.Size = new Size(569, 75);
            panel2.TabIndex = 11;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Bahnschrift", 10.2F, FontStyle.Bold);
            lbTitle.Location = new Point(1, 9);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(42, 21);
            lbTitle.TabIndex = 1;
            lbTitle.Text = "Title";
            // 
            // panel3
            // 
            panel3.BackColor = Color.MediumPurple;
            panel3.Controls.Add(lblGenre);
            panel3.Controls.Add(cmbType);
            panel3.Location = new Point(91, 202);
            panel3.Name = "panel3";
            panel3.Size = new Size(569, 75);
            panel3.TabIndex = 12;
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Bahnschrift", 10.2F, FontStyle.Bold);
            lblGenre.Location = new Point(2, 9);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(55, 21);
            lblGenre.TabIndex = 1;
            lblGenre.Text = "Genre";
            // 
            // panel4
            // 
            panel4.BackColor = Color.MediumPurple;
            panel4.Controls.Add(lblAgeRating);
            panel4.Controls.Add(cmbForWho);
            panel4.Location = new Point(91, 297);
            panel4.Name = "panel4";
            panel4.Size = new Size(569, 75);
            panel4.TabIndex = 13;
            // 
            // lblAgeRating
            // 
            lblAgeRating.AutoSize = true;
            lblAgeRating.Font = new Font("Bahnschrift", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblAgeRating.Location = new Point(4, 9);
            lblAgeRating.Name = "lblAgeRating";
            lblAgeRating.Size = new Size(88, 21);
            lblAgeRating.TabIndex = 1;
            lblAgeRating.Text = "Age rating";
            // 
            // panel5
            // 
            panel5.BackColor = Color.MediumPurple;
            panel5.Controls.Add(lblRating);
            panel5.Controls.Add(cmbRating);
            panel5.Location = new Point(91, 394);
            panel5.Name = "panel5";
            panel5.Size = new Size(569, 75);
            panel5.TabIndex = 14;
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Font = new Font("Bahnschrift", 10.2F, FontStyle.Bold);
            lblRating.Location = new Point(4, 9);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(58, 21);
            lblRating.TabIndex = 1;
            lblRating.Text = "Rating";
            // 
            // panel6
            // 
            panel6.BackColor = Color.MediumPurple;
            panel6.Controls.Add(lblReleaseYear);
            panel6.Controls.Add(cmbReleaseYear);
            panel6.Location = new Point(91, 490);
            panel6.Name = "panel6";
            panel6.Size = new Size(569, 75);
            panel6.TabIndex = 15;
            // 
            // lblReleaseYear
            // 
            lblReleaseYear.AutoSize = true;
            lblReleaseYear.Font = new Font("Bahnschrift", 10.2F, FontStyle.Bold);
            lblReleaseYear.Location = new Point(1, 9);
            lblReleaseYear.Name = "lblReleaseYear";
            lblReleaseYear.Size = new Size(109, 21);
            lblReleaseYear.TabIndex = 1;
            lblReleaseYear.Text = "Release Year";
            // 
            // panel7
            // 
            panel7.BackColor = Color.MediumPurple;
            panel7.Controls.Add(label1);
            panel7.Controls.Add(lblStatus);
            panel7.Controls.Add(cmbStatus);
            panel7.Location = new Point(91, 584);
            panel7.Name = "panel7";
            panel7.Size = new Size(569, 75);
            panel7.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift", 10.2F, FontStyle.Bold);
            label1.Location = new Point(5, 9);
            label1.Name = "label1";
            label1.Size = new Size(64, 21);
            label1.TabIndex = 7;
            label1.Text = "Status ";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(9, 9);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 1;
            // 
            // ItemForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(775, 756);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(panel1);
            Name = "ItemForm";
            Text = "ItemForm";
            Load += ItemForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbCategory;
        private TextBox txtTitle;
        private RJButton btnSave;
        private RJButton btnCancel;
        private ComboBox cmbStatus;
        private ComboBox cmbType;
        private Panel panel1;
        private ComboBox cmbForWho;
        private ComboBox cmbRating;
        private ComboBox cmbReleaseYear;
        private Label lblCategory;
        private Panel panel2;
        private Label lbTitle;
        private Panel panel3;
        private Label lblGenre;
        private Panel panel4;
        private Label lblAgeRating;
        private Panel panel5;
        private Label lblRating;
        private Panel panel6;
        private Label lblReleaseYear;
        private Panel panel7;
        private Label lblStatus;
        private Label label1;
    }
}