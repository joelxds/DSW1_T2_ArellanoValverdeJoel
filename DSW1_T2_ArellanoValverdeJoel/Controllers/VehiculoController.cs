using Microsoft.AspNetCore.Mvc;
using DSW1_T2_ArellanoValverdeJoel.Services;
using DSW1_T2_ArellanoValverdeJoel.Models;

namespace DSW1_T2_ArellanoValverdeJoel.Controllers;

public class VehiculoController : Controller
{
    private readonly IVehiculoServices _vehiculoServices;

    public VehiculoController(IVehiculoServices vehiculoServices)
    {
        _vehiculoServices = vehiculoServices;
    }

    [HttpGet]
    public IEnumerable<Vehiculo> ListarVehiculos()
    {
        return _vehiculoServices.RecuperarVehiculos();
    }

    IActionResult VolverAlListado(string mensaje)
    {
        ViewBag.Mensaje = mensaje;
        return View("Index", ListarVehiculos());
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(ListarVehiculos());
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Vehiculo { Estado = "Disponible" });
    }

    [HttpPost]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid) return View(vehiculo);

        try
        {
            string resultado = _vehiculoServices.GuardarVehiculo(vehiculo);
            return VolverAlListado(resultado == "Exitoso" ? "Vehículo registrado correctamente." : "No se pudo registrar el vehículo.");
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = "Error al registrar: " + ex.Message;
            return View(vehiculo);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        Vehiculo? vehiculo = _vehiculoServices.ObtenerVehiculo(id);
        if (vehiculo == null) return VolverAlListado("El vehículo no existe.");
        return View(vehiculo);
    }

    [HttpPost]
    public IActionResult Editar(Vehiculo vehiculo)
    {
        if (vehiculo.Id <= 0)
        {
            ModelState.AddModelError(string.Empty, "El identificador del vehículo no es válido.");
        }
        if (!ModelState.IsValid) return View(vehiculo);

        try
        {
            string resultado = _vehiculoServices.ActualizarVehiculo(vehiculo);
            return VolverAlListado(resultado == "Exitoso" ? "Vehículo actualizado correctamente." : "No se pudo actualizar el vehículo.");
        }
        catch (Exception ex)
        {
            ViewBag.Mensaje = "Error al actualizar: " + ex.Message;
            return View(vehiculo);
        }
    }

    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        try
        {
            string resultado = _vehiculoServices.EliminarVehiculo(id);
            return VolverAlListado(resultado == "Exitoso" ? "Vehículo eliminado correctamente." : "No se pudo eliminar el vehículo.");
        }
        catch (Exception ex)
        {
            return VolverAlListado("Error al eliminar: " + ex.Message);
        }
    }

    [HttpGet]
    public IActionResult Buscar(string? marca, string? modelo)
    {
        if (string.IsNullOrWhiteSpace(marca) || string.IsNullOrWhiteSpace(modelo))
        {
            return BadRequest(new { mensaje = "Debe ingresar la marca y el modelo." });
        }

        List<Vehiculo> lista = _vehiculoServices.BuscarVehiculos(marca.Trim(), modelo.Trim()).ToList();
        if (lista.Count == 0)
        {
            return NotFound(new { mensaje = "No se encontraron vehículos para esa marca y modelo." });
        }
        return Ok(lista);
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        Vehiculo? vehiculo = _vehiculoServices.ObtenerVehiculo(id);
        if (vehiculo == null)
        {
            return NotFound(new { mensaje = "El vehículo no existe." });
        }
        return Ok(vehiculo);
    }

    [HttpPost]
    public IActionResult Reservar(int id)
    {
        Vehiculo? vehiculo = _vehiculoServices.ObtenerVehiculo(id);
        if (vehiculo == null)
        {
            return NotFound(new { mensaje = "El vehículo no existe." });
        }
        if (vehiculo.Estado != "Disponible")
        {
            return Conflict(new { mensaje = "El vehículo no está disponible. Estado actual: " + vehiculo.Estado });
        }

        string resultado = _vehiculoServices.ReservarVehiculo(id);
        if (resultado != "Exitoso")
        {
            return Conflict(new { mensaje = "No se pudo reservar el vehículo." });
        }
        return Ok(new { mensaje = "Vehículo reservado correctamente.", estado = "Reservado" });
    }

    [HttpPost]
    public IActionResult FinalizarReserva(int id)
    {
        Vehiculo? vehiculo = _vehiculoServices.ObtenerVehiculo(id);
        if (vehiculo == null)
        {
            return NotFound(new { mensaje = "El vehículo no existe." });
        }
        if (vehiculo.Estado != "Reservado")
        {
            return Conflict(new { mensaje = "El vehículo no está reservado. Estado actual: " + vehiculo.Estado });
        }

        string resultado = _vehiculoServices.FinalizarReserva(id);
        if (resultado != "Exitoso")
        {
            return Conflict(new { mensaje = "No se pudo finalizar la reserva." });
        }
        return Ok(new { mensaje = "Reserva finalizada correctamente.", estado = "Disponible" });
    }
}
