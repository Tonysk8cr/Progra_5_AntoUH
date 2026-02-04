using AppControlVehiculos.DTO.Response.Marca;
using AppControlVehiculos.Negocio.Interfaces;
using AppControlVehiculos.Repositorio.Intefaces;


namespace AppControlVehiculos.Negocio.Implementaciones
{
    public class MarcaNegocio : IMarcaNegocio
    {
        private IMarcaRepositorio _repositorio;
        public MarcaNegocio(IMarcaRepositorio repositorio) {
            _repositorio = repositorio;
        }

        public async Task<List<MarcaResponse>> Listar() {
            var lista = await _repositorio.Listar();
            return lista.Select(p => new MarcaResponse
            {
                IdMarca = p.MarcaId,
                Nombre = p.Nombre
            }).ToList();
        }
    }
}
