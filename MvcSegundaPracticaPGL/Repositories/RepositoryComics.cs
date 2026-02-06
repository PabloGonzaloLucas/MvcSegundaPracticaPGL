using Microsoft.Data.SqlClient;
using MvcSegundaPracticaPGL.Models;
using System.Data;

namespace MvcSegundaPracticaPGL.Repositories
{
    public class RepositoryComics
    {
        private DataTable tablaComics;
        private SqlCommand com;
        private SqlConnection cn;

        public RepositoryComics()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COMICS;Persist Security Info=True;User ID=SA;Encrypt=True;TrustServerCertificate=True";
            string sql = "select * from COMICS";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, connectionString);
            this.tablaComics = new DataTable();
            adapter.Fill(this.tablaComics);
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public List<Comic> GetComics()
        {
            var consulta = from datos in tablaComics.AsEnumerable()
                           select datos;

            List<Comic> comics = new List<Comic>();
            foreach (var row in consulta)
            {
                Comic comic = new Comic();
                comic.IdComic = row.Field<int>("IDCOMIC");
                comic.Nombre = row.Field<string>("NOMBRE");
                comic.Descripcion = row.Field<string>("DESCRIPCION");
                comic.Imagen = row.Field<string>("IMAGEN");

                comics.Add(comic);

            }
            return comics;
        }

        public Comic FindComic(int id)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == id
                           select datos;
            Comic comic = new Comic();
            var row = consulta.First();
            comic.IdComic = row.Field<int>("IDCOMIC");
            comic.Nombre = row.Field<string>("NOMBRE");
            comic.Descripcion = row.Field<string>("DESCRIPCION");
            comic.Imagen = row.Field<string>("IMAGEN");

            return comic;
        }

        public async Task CreateComic(Comic comic)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            int idMax = consulta.Max(c => c.Field<int>("IDCOMIC")) + 1;
            string sql = "insert into COMICS values (@idComic, "
               + "@nombre, @imagen, @descripcion)";
            this.com.Parameters.AddWithValue("@idComic", idMax);
            this.com.Parameters.AddWithValue("@nombre", comic.Nombre);
            this.com.Parameters.AddWithValue("@imagen", comic.Imagen);
            this.com.Parameters.AddWithValue("@descripcion", comic.Descripcion);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
