using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEnfermos
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaEnfermos;
        public RepositoryEnfermos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Hospital;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            string sql = "select * from ENFERMO";
       
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaEnfermos = new DataTable();
            ad.Fill(this.tablaEnfermos);
        }
        public List<Enfermo> GetEnfermos()
        {
          
            var consulata = from datos in this.tablaEnfermos.AsEnumerable() select datos;

            List<Enfermo> enfermos = new List<Enfermo>();
  
            foreach (var row in consulata)
            {
                //para extraer datos de un data row 
                //datarow.field<tipodato>("COLUMNA")
                Enfermo enf = new Enfermo();
                enf.Inscripcion = row.Field<string>("INSCRIPCION");
                enf.Apellido = row.Field<string>("APELLIDO");
                enf.Direccion = row.Field<string>("DIRECCION");
                enf.FechaNac = row.Field<DateTime>("FECHA_NAC");
                enf.Sexo = row.Field<string>("S");
                enf.Nss = row.Field<string>("NSS");
                enfermos.Add(enf);
            }
            return enfermos;
        }
        public Enfermo FindEnfermo(string inscripcion)
        {
            var consulta = from datos in this.tablaEnfermos.AsEnumerable() where datos.Field<string>("INSCRIPCION") == inscripcion select datos;
            var row = consulta.First();
            Enfermo enfermo = new Enfermo();
            enfermo.Inscripcion = row.Field<string>("INSCRIPCION");
            enfermo.Apellido = row.Field<string>("APELLIDO");
            enfermo.Direccion = row.Field<string>("DIRECCION");
            enfermo.FechaNac = row.Field<DateTime>("FECHA_NAC");
            enfermo.Sexo = row.Field<string>("S");
            enfermo.Nss = row.Field<string  >("NSS");
            return enfermo;
        }
        public async Task DeleteEnfermoAsync(string inscripcion)
        {
            string sql = "delete from ENFERMO where INSCRIPCION=@inscripcion";
            this.com.Parameters.AddWithValue("@inscripcion", inscripcion);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
