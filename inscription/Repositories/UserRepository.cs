using System.Data.SqlClient;
namespace inscription.Repositories

{
    public class UserRepository
    {
        IConfiguration configuration;
            public UserRepository(IConfiguration configuration)
            {
            this. configuration = configuration;
            }
        public void Add()
        {
            sqlConnection cn = new sqlConnection(Configuration.GetConnectionString("default"));
            cn.Open();
            SqlCommand SqlCommand = new SqlCommand("insert into [User] values('" + u.login + "', '" + u.nom + "', '" + u.prenom + "', '" + u.password + ")", cn);
            SqlCommand.ExecuteNonQuery();
            cn.close();
                
                )
        }

    }


}
