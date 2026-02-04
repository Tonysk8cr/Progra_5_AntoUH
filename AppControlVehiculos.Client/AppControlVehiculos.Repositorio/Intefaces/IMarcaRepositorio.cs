using AppControlVehiculos.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppControlVehiculos.Repositorio.Intefaces
{
    public interface IMarcaRepositorio
    {
        Task<List<Marca>> Listar();
    }
}
