using AppControlVehiculos.AccesoDatos.Models;
using AppControlVehiculos.Entities;
using AppControlVehiculos.Repositorio.Intefaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppControlVehiculos.Repositorio.Implementaciones
{
    public class ModeloRepositorio : IModeloRepositorio
    {
        private readonly AppControlVehiculos.AccesoDatos.Models.DbAbb191BdvehiculosContext _bd;
        public ModeloRepositorio(AppControlVehiculos.AccesoDatos.Models.DbAbb191BdvehiculosContext bd)
        {
            _bd = bd;
        }

        public async Task<List<Modelo>> Listar()
        {
      
            return await _bd.Modelos.Where(p => p.Activo).ToListAsync();
        }
    }
}
