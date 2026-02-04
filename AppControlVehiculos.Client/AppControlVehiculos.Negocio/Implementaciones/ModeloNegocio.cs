using AppControlVehiculos.DTO.Response.Modelo;
using AppControlVehiculos.Negocio.Interfaces;
using AppControlVehiculos.Repositorio.Intefaces;


namespace AppControlVehiculos.Negocio.Implementaciones
{
    public class ModeloNegocio : IModeloNegocio
    {
        private IModeloRepositorio _repositorio;
        public ModeloNegocio(IModeloRepositorio  repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<List<ModeloResponse>> Listar()
        {
            var lista = await _repositorio.Listar();
            return lista.Select(p => new ModeloResponse
            {
                ModeloId = p.ModeloId,
                Nombre = p.Nombre
            }).ToList();
        }
    }
}
