using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModuloPrestamoHexa.Domain.Entities;

namespace ModuloPrestamoHexa.Application.Ports
{
    public interface IPrestamoRepository
    {
        Task<Prestamo> AgregarAsync(Prestamo prestamo);
        Task<Prestamo?> ObtenerPorIdAsync(int id);
        Task<List<Prestamo>> ListarAsync();
        Task ActualizarAsync(Prestamo prestamo);
        Task EliminarAsync(int id);
    }
}
