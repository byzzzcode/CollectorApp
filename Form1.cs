using System;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CollectorApp
{

    public partial class Form1 : Form
    {

        private int selectedItemId = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadItems()
        {
            try {
                //tworzy obiekt połączenia z bazą
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db"))
                {
                    //otworz drzwi do bazy
                    connection.Open();

                    //zmienna przechowująca zapytanie do bazy
                    string query = "SELECT * FROM Items";

                    //(query) - jakie polecenie wykonac, (connection) - na ktorej bazie je wykonac (command) - wykonaj query na bazie connection - troche jak student s = new student();
                    SQLiteCommand command = new SQLiteCommand(query, connection); //wykonaj zapytanie zapisane w query

                    //wykonaj zapytanie i zwróć wyniki
                    SQLiteDataReader reader = command.ExecuteReader();



                    //najprostszy sposob na wystwielanie danych - tworze pustą tabelę
                    DataTable table = new DataTable();

                    //skopiuj wszystkie wyniki z reader do DataTable
                    table.Load(reader);

                    //wyświetl dane z table w dgvItems
                    dgvItems.DataSource = table;

                    //ukryte kolumny
                    string[] hiddenColumns =
                    {
                "Id",
                "CategoryId",
                "Description",
                "MinPlayers",
                "MaxPlayers",
                "BorrowedTo"
            };

                    foreach (string column in hiddenColumns)
                    {
                        dgvItems.Columns[column].Visible = false;
                    }

                    dgvItems.Columns["Status"].DisplayIndex = 5;
                    dgvItems.Columns["BorrowDate"].DisplayIndex = 6;
                    dgvItems.Columns["ReturnDate"].DisplayIndex = 7;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wystąpił błąd podczas ładowania danych: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            //tworzy obiekt połączenia z bazą
            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");

            //otworz drzwi do bazy
            connection.Open();

            LoadItems();

            // tworzenie zapytania do tabeli Categories 
            //////////////////////////////////////////////////////////////////////////////////////////////

            string CategoryQuery = "SELECT * FROM Categories";

            SQLiteCommand Categorycommand = new SQLiteCommand(CategoryQuery, connection);

            SQLiteDataReader CategoryReader = Categorycommand.ExecuteReader();

            DataTable CategoryTable = new DataTable();

            CategoryTable.Load(CategoryReader);

            // kategoria wszystkie
            ////////////////////////////////////////////////////////
            DataRow row = CategoryTable.NewRow();
            row["Id"] = 0;
            row["Name"] = "Wszystkie";

            CategoryTable.Rows.InsertAt(row, 0);
            /////////////////////////////////////////////////////

            // źródłem danych jest tabela
            cmbCategory.DataSource = CategoryTable;
            cmbCategory.ValueMember = "Id";
            cmbCategory.DisplayMember = "Name";

            connection.Close();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //tworzenie nowego okna
            ItemForm itemForm = new ItemForm();

            //wynik zamknięcia Form2 zapisujemy w zmiennej dr
            DialogResult dr = itemForm.ShowDialog();

            if (dr == DialogResult.OK)
            {
                //trzeba to dodac zeby znowu byl connection w btn a nie tylko w FormLoad 
                SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
                connection.Open();

                //dodaj nowy rekor do tabeli items  POZNIEJ - itemForm.CategoryId,  
                string query = "INSERT INTO Items (CategoryId, Title, Type, ForWho, Rating, ReleaseYear, Status) VALUES (@CategoryId, @Title, @Type, @ForWho, @Rating, @ReleaseYear, @Status)";

                //jakie polecenie wykonać, conection na której bazie
                SQLiteCommand command = new SQLiteCommand(query, connection);

                //CtaegoryId - wartosc wybrana w ItemForm
                command.Parameters.AddWithValue("@CategoryId", itemForm.CategoryId);

                //Title - wartosc wybrana w ItemForm
                command.Parameters.AddWithValue("@Title", itemForm.SelectedTitle);

                // gatunek - genre (type)
                command.Parameters.AddWithValue("@Type", itemForm.SelectedType);

                //dla kogo
                command.Parameters.AddWithValue("@ForWho", itemForm.SelectedForWho);

                //rating
                command.Parameters.AddWithValue("@Rating", itemForm.SelectedRating);

                //Release Year
                command.Parameters.AddWithValue("@ReleaseYear", itemForm.SelectedReleaseYear);

                // status - status
                command.Parameters.AddWithValue("@Status", itemForm.SelectedStatus);

                //wykonuje polecenie dodania rekordu 
                command.ExecuteNonQuery();

                //odswieżanie
                LoadItems();

                MessageBox.Show(itemForm.SelectedTitle);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //zabezpieczenie, jesli user nie kliknal zadnego wiersza
            if (selectedItemId == 0)
            {
                MessageBox.Show("Wybierz przedmiot do usunięcia");
                return;
            }

            //zapytanie do SQL
            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
            connection.Open();

            //DELETE FROM Items WHERE Id=5
            string query = "DELETE FROM Items WHERE Id = @Id";

            //query - jakie polecenie wykonać, connection - na której bazie
            SQLiteCommand command = new SQLiteCommand(query, connection);


            command.Parameters.AddWithValue("@Id", selectedItemId);

            DialogResult result = MessageBox.Show("Czy na pewno usunąć ten rekord?", "Potwierdzenie", MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
            {
                return;
            }

            command.ExecuteNonQuery();

            //odświeżanie DataGridView
            LoadItems();

            //zeby po usunięciu starego rekordu program nie pamietał już jego Id
            selectedItemId = 0;

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //zabezpieczenie
            if (selectedItemId == 0)
            {
                MessageBox.Show("Wybierz przedmiot do edycji");
                return;
            }

            //tworzenie nowego okna 
            ItemForm itemForm = new ItemForm();

            // połączenie z bazą
            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
            connection.Open();

            string query = "SELECT * FROM Items WHERE Id = @Id";

            SQLiteCommand command = new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue("@Id", selectedItemId);

            SQLiteDataReader reader = command.ExecuteReader();

            ///////////////////////////////////////////////////////////////////////////////////////////////////// TU SIE ZAPYTAC NIZEJ 

            //czy znaleziono rekord
            if (reader.Read())
            {
                //MessageBox.Show(reader["Title"].ToString());

                itemForm.SelectedTitle = reader["Title"].ToString();

                itemForm.SelectedType = reader["Type"].ToString();

                itemForm.SelectedForWho = reader["ForWho"].ToString();

                itemForm.SelectedRating = reader["Rating"].ToString();

                itemForm.SelectedReleaseYear = reader["ReleaseYear"].ToString();

                itemForm.SelectedStatus = reader["Status"].ToString();

                itemForm.CategoryId = Convert.ToInt32(reader["CategoryId"]);

            }

            reader.Close();
            connection.Close();

            //po kliknieciu otwiera sie formularz
            DialogResult dr = itemForm.ShowDialog();

            if (dr == DialogResult.OK)
            {
                SQLiteConnection connection2 = new SQLiteConnection("Data Source=CollectorApp.db");

                connection2.Open();

                string updateQuery = "UPDATE Items SET CategoryId = @CategoryId, Title = @Title, Type = @Type, ForWho = @ForWho, Rating = @Rating, ReleaseYear = @ReleaseYear, Status = @Status WHERE Id = @Id";

                SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection2);

                updateCommand.Parameters.AddWithValue("@CategoryId", itemForm.CategoryId);

                updateCommand.Parameters.AddWithValue("@Title", itemForm.SelectedTitle);

                updateCommand.Parameters.AddWithValue("@Type", itemForm.SelectedType);  // powtarzający się kod jest noob junior way ale na to podobno nie ma one liner'a??
                                                                                            //zrobiłam to w metodzie, wyskawiał jakiś błąd przy uruchamianu
                updateCommand.Parameters.AddWithValue("@ForWho", itemForm.SelectedForWho);

                updateCommand.Parameters.AddWithValue("@Rating", itemForm.SelectedRating);

                updateCommand.Parameters.AddWithValue("@ReleaseYear", itemForm.SelectedReleaseYear);

                updateCommand.Parameters.AddWithValue("@Id", selectedItemId);

                updateCommand.Parameters.AddWithValue("@Status", itemForm.SelectedStatus);

                updateCommand.ExecuteNonQuery();

                LoadItems();

            }


        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedItemId = Convert.ToInt32(dgvItems.CurrentRow.Cells["Id"].Value);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
            connection.Open();

            string query = "SELECT * FROM Items WHERE Title LIKE @Search";

            SQLiteCommand command = new SQLiteCommand(query, connection);

            // szukany podobny tekst
            command.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");

            //reader - pudełko z wynikami z bazy, command - przygotowane zapytanie do SQL 
            SQLiteDataReader reader = command.ExecuteReader();

            //tworzy pustą tabelę w pamięci 
            DataTable table = new DataTable();

            //kopiowanie wszystkiego z reader do table
            table.Load(reader);

            //mowi DGV źródłem danych jest table 
            dgvItems.DataSource = table;

        }

        // szukanie kategorii przez uzytkownika
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbCategory.SelectedValue is DataRowView)
                return;

            if (Convert.ToInt32(cmbCategory.SelectedValue) == 0)
            {
                LoadItems();
                return;
            }

            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
            connection.Open();

            string query = "SELECT * FROM Items WHERE CategoryId = @CategoryId";

            SQLiteCommand command = new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryId", cmbCategory.SelectedValue);

            SQLiteDataReader reader = command.ExecuteReader();

            DataTable table = new DataTable();

            table.Load(reader);

            dgvItems.DataSource = table;

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {

            if (selectedItemId == 0)
            {
                MessageBox.Show("Wybierz przedmiot do wypożyczenia");
                return;
            }


            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
            connection.Open();

            string query = "SELECT Status FROM Items WHERE Id = @Id";

            SQLiteCommand command = new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue("@Id", selectedItemId);

            //pobranie statusu
            object result = command.ExecuteScalar();

            if (result == null)
            {
                MessageBox.Show("Nie znaleziono przedmiotu w bazie danych");
                return;
            }

            string status = result.ToString();


            if (status == "Unavailable")
            {
                MessageBox.Show("Przedmiot jest już wypożyczony");
                return;
            }

            string updateQuery = "UPDATE Items SET Status = 'Unavailable', BorrowDate = @BorrowDate, ReturnDate = @ReturnDate WHERE Id = @Id";

            SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue("@Id", selectedItemId);

            // borrow date + return date
            updateCommand.Parameters.AddWithValue("@BorrowDate", DateTime.Today.ToString("yyyy-MM-dd"));

            updateCommand.Parameters.AddWithValue("@ReturnDate", DateTime.Today.AddDays(14).ToString("yyyy-MM-dd"));


            updateCommand.ExecuteNonQuery();

            MessageBox.Show("Przedmiot został wypożyczony");

            LoadItems();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Wybierz przedmiot do zwrotu");
                return;
            }

            SQLiteConnection connection = new SQLiteConnection("Data Source=CollectorApp.db");
            connection.Open();

            string query = "SELECT Status FROM Items WHERE Id = @Id";

            SQLiteCommand command = new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue("@Id", selectedItemId);

            object result = command.ExecuteScalar();

            if (result == null)
            {
                MessageBox.Show("Nie znaleziono przedmiotu w bazie danych");
                return;
            }

            string status = result.ToString();

            if (status == "Available")
            {
                MessageBox.Show("Przedmiot jest już dostępny");
                return;
            }

            //string updateQuery = "UPDATE Items SET Status = 'Available' WHERE Id = @Id";
            string updateQuery = "UPDATE Items SET Status = 'Available', BorrowDate = NULL, ReturnDate = NULL WHERE Id = @Id";

            SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue("@Id", selectedItemId);


            //borrow + return date 
            updateCommand.Parameters.AddWithValue("@BorrowDate", DateTime.Today.ToString("yyyy-MM-dd"));

            updateCommand.Parameters.AddWithValue("@ReturnDate", DateTime.Today.AddDays(14).ToString("yyyy-MM-dd"));

            updateCommand.ExecuteNonQuery();

            MessageBox.Show("Przedmiot został zwrócony");

            LoadItems();



        }
    }
}

