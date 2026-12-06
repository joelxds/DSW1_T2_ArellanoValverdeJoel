using System.Data;
using Microsoft.Data.SqlClient;
using DSW1_T2_ArellanoValverdeJoel.Models;

namespace DSW1_T2_ArellanoValverdeJoel.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly IConfiguration _configuration;

    public VehiculoRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IEnumerable<Vehiculo> recuperarDatos(string storeProcedure, Dictionary<string, object>? parametros = null)
    {
        List<Vehiculo> listVehiculos = new List<Vehiculo>();
        using (SqlConnection sqlConnection = new SqlConnection(_configuration["ConnectionStrings:BD"]))
        {
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(storeProcedure, sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            if (parametros != null)
            {
                foreach (var parametro in parametros)
                {
                    sqlCommand.Parameters.AddWithValue(parametro.Key, parametro.Value ?? DBNull.Value);
                }
            }
            using (SqlDataReader dr = sqlCommand.ExecuteReader())
            {
                while (dr.Read())
                {
                    listVehiculos.Add(new Vehiculo
                    {
                        Id = dr.GetInt32(0),
                        Placa = dr.GetString(1),
                        Marca = dr.GetString(2),
                        Modelo = dr.GetString(3),
                        Anio = dr.GetInt32(4),
                        Precio = dr.GetDecimal(5),
                        Estado = dr.GetString(6)
                    });
                }
            }
        }
        return listVehiculos;
    }

    public int ejecutarComando(string storeProcedure, Dictionary<string, object> parametros)
    {
        using (SqlConnection sqlConnection = new SqlConnection(_configuration["ConnectionStrings:BD"]))
        {
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(storeProcedure, sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            foreach (var parametro in parametros)
            {
                sqlCommand.Parameters.AddWithValue(parametro.Key, parametro.Value ?? DBNull.Value);
            }
            return sqlCommand.ExecuteNonQuery();
        }
    }
}
