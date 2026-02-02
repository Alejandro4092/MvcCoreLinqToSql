using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;
using System.Security.Cryptography;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEmpleados
    {
        //solo tendremos una tabla a nivel de clase para nuestras consultas

        private DataTable tablaEmpleados;

        public RepositoryEmpleados()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Hospital;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from EMP";
            //Creamos el puente entre sql y linq
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaEmpleados = new DataTable();
            //TRAEMOS LOS DATOS PARA LINQ
            ad.Fill(this.tablaEmpleados);
        }
        public List<Empleado> GetEmplados()
        {
            //las consulatas se almacenan en genericos(var)
            var consulata = from datos in this.tablaEmpleados.AsEnumerable() select datos;
            //ahora mismo tenemos dentro de la consulta la informacion de los empleados
            //los datos vienen en formato tabla cada elemento de una tabla es una fila.
            //Debemos recorrer las filas extraerlas y convertirlas a nuestro model Empleado
            List<Empleado> empleados = new List<Empleado>();
            //recorremos cada fila de la consultas
            foreach(var row in consulata)
            {
                //para extraer datos de un data row 
                //datarow.field<tipodato>("COLUMNA")
                Empleado emp = new Empleado();
                emp.IdEmpeado = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.IdDepartamento = row.Field<int>("DEPT_NO");
                empleados.Add(emp);
            }
            return empleados;
        }
        public Empleado FindEmpleado(int idEmpleado)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable() where datos.Field<int>("EMP_NO") == idEmpleado select datos;
            var row = consulta.First();
            Empleado empleado = new Empleado();
            empleado.IdEmpeado = row.Field<int>("EMP_NO");
            empleado.Apellido = row.Field<string>("APELLIDO");
            empleado.Oficio = row.Field<string>("OFICIO");
            empleado.Salario = row.Field<int>("SALARIO");
            empleado.IdDepartamento = row.Field<int>("DEPT_NO");
            return empleado;
        }
        public List<Empleado> GetEmpleadosOficioSalario(string oficio, int salario)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<string>("OFICIO") == oficio
                           && datos.Field<int>("SALARIO") >= salario
                           select datos;
            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {
                List<Empleado> empleados = new List<Empleado>();
                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado
                    {
                        IdEmpeado = row.Field<int>("EMP_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Oficio = row.Field<string>("OFICIO"),
                        Salario = row.Field<int>("SALARIO"),
                        IdDepartamento = row.Field<int>("DEPT_NO"),

                    };
                    empleados.Add(emp);
                }
                return empleados;
            }
                
        }
        public ResumenEmpleados GetEmpleadosOficio(string oficio)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable() where datos.Field<string>("OFICIO")== oficio
                           orderby datos.Field<string>("OFICIO")select datos;


            consulta = consulta.OrderBy(z => z.Field<int>("SALARIO"));
    
            if (consulta.Count() == 0)
            {
                return new ResumenEmpleados
                {
                    Personas = 0,
                    MaximoSalarial = 0,
                    MediaSalarial = 0,
                    Empleados = null
                };
            }
    
            int personas = consulta.Count();
            int maximo = consulta.Max(x => x.Field<int>("SALARIO"));
            double media = consulta.Average(x => x.Field<int>("SALARIO"));
            List<Empleado> empleados = new List<Empleado>();
            foreach (var row in consulta)
            {
                Empleado emp = new Empleado
                {
                    IdEmpeado = row.Field<int>("EMP_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Oficio = row.Field<string>("OFICIO"),
                    Salario = row.Field<int>("SALARIO"),
                    IdDepartamento = row.Field<int>("DEPT_NO"),
                };
                empleados.Add(emp);
            }
            ResumenEmpleados model = new ResumenEmpleados();
            model.Personas = personas;
            model.MaximoSalarial = maximo;
            model.MediaSalarial = media;
            model.Empleados = empleados;
            return model;
        }
        public List<string> GetOficios()
        {
            var consulta = (from datos in this.tablaEmpleados.AsEnumerable() select datos.Field<string>("OFICIO")).Distinct();
            //ahora mismo ya tenemos lo que necesitamos un conjuto de string
            //la norma suele ser devolver la coleccion generica list<T>
            return consulta.ToList();
        }
    }
}
