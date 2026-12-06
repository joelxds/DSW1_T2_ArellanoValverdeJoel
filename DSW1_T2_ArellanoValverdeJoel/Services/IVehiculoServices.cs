using DSW1_T2_ArellanoValverdeJoel.Models;

namespace DSW1_T2_ArellanoValverdeJoel.Services;

public interface IVehiculoServices
{
    IEnumerable<Vehiculo> RecuperarVehiculos();
    IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo);
    Vehiculo? ObtenerVehiculo(int id);
    string GuardarVehiculo(Vehiculo vehiculo);
    string ActualizarVehiculo(Vehiculo vehiculo);
    string EliminarVehiculo(int id);
    string ReservarVehiculo(int id);
    string FinalizarReserva(int id);
}
