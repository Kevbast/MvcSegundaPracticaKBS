using Microsoft.Data.SqlClient;
using MvcSegundaPracticaKBS.Models;
using System.Data;

namespace MvcSegundaPracticaKBS.Repositories
{
    public class RepositoryComics
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaComics;

        public RepositoryComics()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COMICS;Persist Security Info=True;User ID=sa;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;

            string sql = "select * from COMICS";
            //CREAMOS EL ADAPTADOR PUENTE ENTRE SQL SERVER Y LINQ
            SqlDataAdapter ad = new SqlDataAdapter(sql, this.cn);//es lo mismo que connectionstring aqui
            this.tablaComics = new DataTable();
            ad.Fill(this.tablaComics);
        }
        public List<Comic> GetComics()
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            List<Comic> comics = new List<Comic>();

            foreach (var row in consulta)
            {
                Comic c = new Comic();
                c.Idcomic = row.Field<int>("IDCOMIC");//Mirar bien las variables
                c.Nombre = row.Field<string>("NOMBRE");
                c.Imagen = row.Field<string>("IMAGEN");
                c.Descripcion = row.Field<string>("DESCRIPCION");


                comics.Add(c);//añadimos
            }
            return comics;

        }

        //ENCONTRAMOS AL EMPLEADO DE LA PLANTILLA POR SU EMPNO
        public Comic FindComic(int idcomic)
        {
            //FILTRAMOS NUESTRA CONSULTA
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == idcomic
                           select datos;
            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {
                //DEVUELVE SOLA UNA FILA,PERO LINQ SIEMPRE DEVUELVE UN CONJUNTO
                //DENTRO DE ESTE CONJUTO TENEMOS MÉTODOS LAMBDA PARA HACER COSITAS QUE YA IREMOS VIENDO
                //POR EJEMPLO PODRIAMOS CONTAR,PODRIAMOS SABER EL MAXIMO O RECUPERAR EL PRIMER ELEMENTO DEL CONJUNTO
                var row = consulta.First();
                Comic c = new Comic();
                c.Idcomic = row.Field<int>("IDCOMIC");//Mirar bien las variables
                c.Nombre = row.Field<string>("NOMBRE");
                c.Imagen = row.Field<string>("IMAGEN");
                c.Descripcion = row.Field<string>("DESCRIPCION");

                return c;
            }
        }

        //int maxId = consulta.Max(x => x.Field<int>("IDCOMIC"));

        //PASAMOS CON LA FUNCION INSERT/UPDATE
        public async Task InsertComic
           (string nombre, string imagen, string descripcion)

        {
            //el idcomics lo sacamos de la consulta de linq
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            int maxId = consulta.Max(x => x.Field<int>("IDCOMIC"));
            maxId++;

            string sql = "INSERT INTO COMICS values(@idcomic,@nombre,@imagen,@descripcion)";

            this.com.Parameters.AddWithValue("@idcomic", maxId);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@imagen", imagen);
            this.com.Parameters.AddWithValue("@descripcion", descripcion);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();

            this.com.Parameters.Clear();//LIMPIAMOS PARAMETROS SIEMPRE
        }







    }
}
