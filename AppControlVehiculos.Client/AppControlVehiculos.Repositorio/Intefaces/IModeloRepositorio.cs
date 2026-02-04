using AppControlVehiculos.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppControlVehiculos.Repositorio.Intefaces
{
    public interface IModeloRepositorio
    {

        Task<List<Modelo>> Listar();
    }
}
