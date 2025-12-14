using CoracoesPeludos.Classes.Animal.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Animal;

[Route("api/animals")]
[ApiController]
[Produces("application/json")]
public class AnimalController(AnimalHandler handler) : Controller
{
    /// <summary>
    /// Recupera um animal pelo ID.
    /// </summary>
    /// <param name="id">ID do animal</param>
    /// <returns>Detalhes do animal</returns>
    /// <response code="200">Retorna o animal encontrado</response>
    /// <response code="404">Se o animal não for encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var result = await handler.GetById(id);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Cria um Animal.
    /// </summary>
    /// <param name="cmd">Comando com os dados do Animal</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ICommandResult), 201)]
    [ProducesResponseType(400)]
    public async Task<ICommandResult> Create([FromForm] CreateEditAnimalCommand cmd)
    {
        return await handler.Create(cmd);
    }

    /// <summary>
    /// Atualiza os dados de um animal já cadastrado.
    /// </summary>
    /// <param name="id">ID do animal que será atualizado.</param>
    /// <param name="cmd">Objeto contendo os dados do animal a serem atualizados.</param>
    /// <returns>Resultado da atualização</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ICommandResult> UpdateAnimalAsync([FromForm] CreateEditAnimalCommand cmd)
    {
        return await handler.Update(cmd);
    }

    /// <summary>
    /// Remove logicamente um animal.
    /// </summary>
    /// <param name="id">Identificador único do animal a ser removido.</param>
    /// <returns>Resultado da remoção</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> Delete([FromRoute] Guid id)
    {
        return await handler.Delete(id);
    }

    /// <summary>
    /// Recupera lista de animais de forma paginada com possibilidade de busca.
    /// </summary>
    /// <param name="paginationParams">Parâmetros de paginação e busca</param>
    /// <returns>Retorna um ICommandResult com os Animais paginados</returns>
    [HttpGet("paginated")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    public async Task<ICommandResult> GetPaginate([FromQuery] PaginationAnimalParams paginationParams)
    {
        return await handler.GetPaginate(paginationParams);
    }
}
