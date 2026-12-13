using System.Data.SqlClient;

public class DBAccess
{
    string connectionString = @"Data Source=.;Initial Catalog=DigitalWalletDB;Integrated Security=True;TrustServerCertificate=True";

    public SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}