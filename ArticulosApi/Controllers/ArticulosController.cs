using Microsoft.AspNetCore.Mvc;
using ArticulosApi.Repositorio;
using AutoMapper;
using ArticulosApi.Dto;
using ArticulosApi.Models;

namespace ArticulosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        private readonly IArticuloRepositorio _articuloRepositorio;
        private readonly IMapper _mapper;

        public ArticulosController(IArticuloRepositorio articuloRepositorio, IMapper mapper)
        {
            _articuloRepositorio = articuloRepositorio;
            _mapper = mapper;
        }

        //  GET: api/Articulos
        [HttpGet]
        public ActionResult<IEnumerable<ArticuloDto>> GetArticulos()
        {
            var articulos = _articuloRepositorio.GetArticulos();
            var articulosDto = _mapper.Map<IEnumerable<ArticuloDto>>(articulos);
            return Ok(articulosDto);
        }

        //  GET: api/Articulos/5
        [HttpGet("{id}")]
        public ActionResult<ArticuloDto> GetArticuloById(int id)
        {
            var articulo = _articuloRepositorio.GetArticuloById(id);
            if (articulo == null)
                return NotFound();

            var articuloDto = _mapper.Map<ArticuloDto>(articulo);
            return Ok(articuloDto);
        }

        //  POST: api/Articulos
        [HttpPost]
        public ActionResult CrearArticulo([FromBody] ArticuloDto articuloDto)
        {
            if (articuloDto == null)
                return BadRequest();

            var articulo = _mapper.Map<Articulo>(articuloDto);
            _articuloRepositorio.CrearArticulo(articulo);

            return Ok("Artículo creado correctamente");
        }

        //  PUT: api/Articulos/5
        [HttpPut("{id}")]
        public ActionResult ActualizarArticulo(int id, [FromBody] ArticuloDto articuloDto)
        {
            if (id != articuloDto.Id)
                return BadRequest("El ID del artículo no coincide");

            var articulo = _mapper.Map<Articulo>(articuloDto);
            _articuloRepositorio.ActualizarArticulo(articulo);

            return Ok("Artículo actualizado correctamente");
        }

        //  DELETE: api/Articulos/5
        [HttpDelete("{id}")]
        public ActionResult EliminarArticulo(int id)
        {
            _articuloRepositorio.EliminarArticulo(id);
            return Ok("Artículo eliminado correctamente");
        }
    }
}

