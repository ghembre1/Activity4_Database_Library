using Microsoft.Data.SqlClient;

namespace Activity4_Database_Library
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreateRecord_Click(object sender, EventArgs e)
        {
            string connectionString;

            connectionString = @"Data Source=BB21311\FALLOOPSQL_BLAKE; Initial Catalog=Library; User ID=LibraryUser; Password=Cats10676!; TrustServerCertificate=True";

            SqlConnection currconnection;
            currconnection = new SqlConnection(connectionString);
            currconnection.Open();

            string BookTitle = txtBookTitle.Text;
            string BookAuthor = txtBookAuthor.Text;
            string Genre = txtBoxGenre.Text;
            string Pages = txtBoxPages.Text;

            string sqlStatement = "Insert into dbo.Books (BookTitle, BookAuthor, Genre, Pages) Values (@BookTitle, @BookAuthor, @Genre, @Pages)";

            SqlCommand myQuery = new SqlCommand(sqlStatement, currconnection);
            myQuery.Parameters.AddWithValue("@BookTitle", BookTitle);
            myQuery.Parameters.AddWithValue("@BookAuthor", BookAuthor);
            myQuery.Parameters.AddWithValue("@Genre", Genre);
            myQuery.Parameters.AddWithValue("@Pages", Pages);
            myQuery.ExecuteNonQuery();

            currconnection.Close();
        }

        private void btnGetRecords_Click(object sender, EventArgs e)
        {
            listboxOutput.Items.Clear();

            string connectionString;

            connectionString = @"Data Source=BB21311\FALLOOPSQL_BLAKE; Initial Catalog=Library; User ID=LibraryUser; Password=Cats10676!; TrustServerCertificate=True";

            SqlConnection currconnection;
            currconnection = new SqlConnection(connectionString);
            currconnection.Open();

            string sqlStatement = "Select * From dbo.Books";
            SqlCommand myQuery = new SqlCommand(sqlStatement, currconnection);

            SqlDataReader myReader = myQuery.ExecuteReader();

            while (myReader.Read())
            {
                listboxOutput.Items.Add("BookTitle: " + myReader["BookTitle"]);
                listboxOutput.Items.Add("BookAuthor: " + myReader["BookAuthor"]);
                listboxOutput.Items.Add("BookID: " + myReader["BookID"]);
                listboxOutput.Items.Add("Genre: " + myReader["Genre"]);
                listboxOutput.Items.Add("Pages: " + myReader["Pages"]);
            }

            currconnection.Close();
        }
    }
}
