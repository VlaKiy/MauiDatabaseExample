using Npgsql;

namespace ZhestkiyDatabase
{
    public partial class MainPage : ContentPage
    {
        private NpgsqlConnection connection;

        public MainPage()
        {
            InitializeComponent();

            connection = new NpgsqlConnection("server=localhost;user id=postgres;password=123456;database=\"parik\"");
            connection.Open();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand(
                "INSERT INTO clients (name, email) VALUES (@name, @email)",
                connection);

            command.Parameters.AddWithValue("name", nameEntry.Text);
            command.Parameters.AddWithValue("email", emailEntry.Text);

            command.ExecuteNonQuery();
        }
    }
}