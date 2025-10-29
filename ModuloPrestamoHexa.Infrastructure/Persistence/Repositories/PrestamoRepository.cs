using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModuloPrestamoHexa.Application.Ports;
using ModuloPrestamoHexa.Domain.Entities;

namespace ModuloPrestamoHexa.Infrastructure.Persistence.Repositories
{

    public class PrestamoRepository : IPrestamoRepository
    {
        private static readonly List<Prestamo> prestamos = new();

        public Task<Prestamo> AgregarAsync(Prestamo prestamo)
        {
            prestamo.Id = prestamos.Count + 1;
            prestamos.Add(prestamo);
            return Task.FromResult(prestamo);
        }

        public Task<List<Prestamo>> ListarAsync()
            => Task.FromResult(prestamos);

        public Task<Prestamo?> ObtenerPorIdAsync(int id)
            => Task.FromResult(prestamos.FirstOrDefault(p => p.Id == id));

        public Task ActualizarAsync(Prestamo prestamo)
        {
            var index = prestamos.FindIndex(p => p.Id == prestamo.Id);
            if (index != -1)
                prestamos[index] = prestamo;
            return Task.CompletedTask;
        }

        public Task EliminarAsync(int id)
        {
            var prestamo = prestamos.FirstOrDefault(p => p.Id == id);
            if (prestamo != null)
                prestamos.Remove(prestamo);
            return Task.CompletedTask;
        }
    }

}
