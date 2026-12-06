using DSW1_T2_ArellanoValverdeJoel.Models;
using DSW1_T2_ArellanoValverdeJoel.Repositories;

namespace DSW1_T2_ArellanoValverdeJoel.Services;

public class VehiculoServices : IVehiculoServices
{
    private readonly IVehiculoRepository _vehiculoRepository;

    public VehiculoServices(IVehiculoRepository vehiculoRepository)
    {
        _vehiculoRepository = vehiculoRepository;
    }

    public IEnumerable<Vehiculo> RecuperarVehiculos()
    {
        return _vehiculoRepository.recuperarDatos("usp_ListarVehiculos") ?? new List<Vehiculo>();
    }

    public IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Marca", marca },
            { "@Modelo", modelo }
        };
        return _vehiculoRepository.recuperarDatos("usp_BuscarVehiculos", parametros) ?? new List<Vehiculo>();
    }

    public Vehiculo? ObtenerVehiculo(int id)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Id", id }
        };
        return _vehiculoRepository.recuperarDatos("usp_ObtenerVehiculo", parametros).FirstOrDefault();
    }

    public string GuardarVehiculo(Vehiculo vehiculo)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Placa", vehiculo.Placa.Trim() },
            { "@Marca", vehiculo.Marca.Trim() },
            { "@Modelo", vehiculo.Modelo.Trim() },
            { "@Anio", vehiculo.Anio!.Value },
            { "@Precio", vehiculo.Precio!.Value },
            { "@Estado", vehiculo.Estado }
        };
        return _vehiculoRepository.ejecutarComando("usp_RegistrarVehiculo", parametros) > 0 ? "Exitoso" : "Fallo";
    }

    public string ActualizarVehiculo(Vehiculo vehiculo)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Id", vehiculo.Id },
            { "@Placa", vehiculo.Placa.Trim() },
            { "@Marca", vehiculo.Marca.Trim() },
            { "@Modelo", vehiculo.Modelo.Trim() },
            { "@Anio", vehiculo.Anio!.Value },
            { "@Precio", vehiculo.Precio!.Value },
            { "@Estado", vehiculo.Estado }
        };
        return _vehiculoRepository.ejecutarComando("usp_ActualizarVehiculo", parametros) > 0 ? "Exitoso" : "Fallo";
    }

    public string EliminarVehiculo(int id)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Id", id }
        };
        return _vehiculoRepository.ejecutarComando("usp_EliminarVehiculo", parametros) > 0 ? "Exitoso" : "Fallo";
    }

    public string ReservarVehiculo(int id)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Id", id }
        };
        return _vehiculoRepository.ejecutarComando("usp_ReservarVehiculo", parametros) > 0 ? "Exitoso" : "Fallo";
    }

    public string FinalizarReserva(int id)
    {
        Dictionary<string, object> parametros = new Dictionary<string, object>
        {
            { "@Id", id }
        };
        return _vehiculoRepository.ejecutarComando("usp_FinalizarReservaVehiculo", parametros) > 0 ? "Exitoso" : "Fallo";
    }
}
