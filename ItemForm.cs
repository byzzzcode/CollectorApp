using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CollectorApp
{
    public partial class ItemForm : Form
    {
        private int categoryToSelect = 0;
        public ItemForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Wpisz tytuł");
                return;
            }

            // sprawdzamy, czy rok jest prawidłową liczbą
            if (!int.TryParse(cmbReleaseYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Wpisz prawidłowy rok");
                return;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void ItemForm_Load(object sender, EventArgs e)
        {

            // to samo co w Form1
            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");

            connection.Open();

            string CategoryQuery = "SELECT * FROM Categories";

            SQLiteCommand Categorycommand = new SQLiteCommand(CategoryQuery, connection);

            SQLiteDataReader CategoryReader = Categorycommand.ExecuteReader();

            DataTable CategoryTable = new DataTable();

            CategoryTable.Load(CategoryReader);

            // źródłem danych jest tabela
            cmbCategory.DataSource = CategoryTable;
            cmbCategory.ValueMember = "Id";
            cmbCategory.DisplayMember = "Name";
            //////////////////////////////////
            ///


            if (categoryToSelect != 0)
            {
                cmbCategory.SelectedValue = categoryToSelect;
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            //ReleaseYear
            for (int year = DateTime.Now.Year; year >= 1900; year--)
            {
                cmbReleaseYear.Items.Add(year);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }


        private void cmbReleaseYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            // wpisywanie tylko cyfr 0 - 9 w release year 
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }



        //jaka kategoria została wybrana

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CategoryId
        {
            get { return Convert.ToInt32(cmbCategory.SelectedValue); }
            set { categoryToSelect = value; }

        }


        //jaki tytul wpisano 
        //To nie jest właściwość do zapisywania w Designerze. To jest tylko pomocnicza właściwość dla Form1.Ignoruj ją.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedTitle
        {
            get { return txtTitle.Text; }
            set { txtTitle.Text = value; }

        }

        //Enkapsulacja - odczytywanie i ustawianie danych z ItemForm w prosty i bezpieczny sposób odczytu dla Form1
        //nie pokazuj tej właściwości w oknie Properties 
        [Browsable(false)]
        //nie zapisuj tej właściwosci do pliku Designer.cs
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        //wlasciwosc o nazwie SelectedStatus
        public string SelectedStatus
        {
            //zwraca wybraną właściwość
            get { return cmbStatus.Text; }
            //ustawia wybraną wartość
            set { cmbStatus.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedType
        {
            get { return cmbType.Text; }
            set { cmbType.Text = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedForWho
        {
            get { return cmbForWho.Text; }
            set { cmbForWho.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedRating
        {
            get { return cmbRating.Text; }
            set { cmbRating.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedReleaseYear
        {
            get { return cmbReleaseYear.Text; }
            set { cmbReleaseYear.Text = value; }
        }



    }
}
