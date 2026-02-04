using AppControlVehiculos.AccesoDatos.Models;
using AppControlVehiculos.Entities;
using AppControlVehiculos.Repositorio.Intefaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppControlVehiculos.Repositorio.Implementaciones
{
    public class MarcaRepositorio : IMarcaRepositorio
    {
        private readonly AppControlVehiculos.AccesoDatos.Models.DbAbb191BdvehiculosContext _bd;
        public MarcaRepositorio(AppControlVehiculos.AccesoDatos.Models.DbAbb191BdvehiculosContext bd)
        {
            _bd = bd;
        }

        public async Task<List<Marca>> Listar()
        {
            return await _bd.Marcas.Where(p => p.Activo).ToListAsync();
        }
    }
}
