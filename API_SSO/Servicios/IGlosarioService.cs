using API_SSO.DTO;
using Microsoft.EntityFrameworkCore;

namespace API_SSO.Servicios
{
    public interface IGlosarioService<T> where T : DbContext
    {
        public Task<GlosarioDTO> CrearYObtener(GlosarioDTO glosarioDTO);
        public Task<RespuestaDTO> Editar(GlosarioDTO glosarioDTO);
        public Task<RespuestaDTO> Eliminar(int IdGlosario);
        public Task<GlosarioDTO> ObtenerXId(int IdGlosario);
        public Task<List<GlosarioDTO>> ObtenerTodos();
    }
}