using System.Data.SqlClient;

namespace gestion_biblio_ihec
{
    public static class DbHelper
    {
        // 1) Chaîne de connexion en dur (ou lisez-la depuis Environment.GetEnvironmentVariable)
        private const string ConnectionString =
            @"Data Source=DESKTOP-R9TURLU;
              Initial Catalog=Bibli_BD;
              Integrated Security=True;";

        // 2) Méthode qui vous retourne une SqlConnection prête à l'emploi
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
