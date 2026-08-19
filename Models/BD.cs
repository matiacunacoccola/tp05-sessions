using Dapper;
using Microsoft.Data.SqlClient;
using TP05_SESSIONS.Models;

namespace TP05_SESSIONS
{
    public class BD
    {
        private string connectionString= "Server=localhost;Database=session;Trusted_Connection=True;TrustServerCertificate=True;";

        public Usuario BuscarUsuario(string nombreUsuario, string contraseña)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Usuario WHERE nombreUsuario = @nombreUsuario AND contraseña = @contraseña";

                return connection.QueryFirstOrDefault<Usuario>(query,new {nombreUsuario = nombreUsuario,contraseña = contraseña});
            }
        }

        public Usuario BuscarUsuarioPorNombre(string nombreUsuario)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Usuario WHERE nombreUsuario = @nombreUsuario";

                return connection.QueryFirstOrDefault<Usuario>(query,new {nombreUsuario = nombreUsuario});
            }
        }

        public void RegistrarUsuario(Usuario usuario)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query= "INSERT INTO Usuario (nombre, apellido, nombreUsuario, contraseña, tipousuario) VALUES (@nombre, @apellido, @nombreUsuario, @contraseña, @tipousuario)";
                connection.Execute(query, usuario);
            }
        }
    }
}