using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModuloPrestamoHexa.Application.Ports;
using ModuloPrestamoHexa.Domain.Entities;

namespace ModuloPrestamoHexa.Application.UseCases.CrearPrestamo
{
    public class CrearPrestamoHandler
    {
        private readonly IPrestamoRepository _repository;

        public CrearPrestamoHandler(IPrestamoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Prestamo> EjecutarAsync(Prestamo prestamo)
        {
            return await _repository.AgregarAsync(prestamo);
        }
    }
}
