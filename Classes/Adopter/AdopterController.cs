using CoracoesPeludos.Classes.Adopter.Commands;
using CoracoesPeludos.Classes.Animal.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Adopter;

[Route("api/adopter")]
[ApiController]
[Produces("application/json")]
public class AdopterController(AdopterHandler handler) : Controller
{
    /// <summary>
    /// Recupera Adotantes de forma paginada com possibilidade de busca.
    /// </summary>
    /// <param name="paginationParams">Parâmetros de paginação e busca</param>
    /// <returns>Retorna um ICommandResult com as Adotantes paginadas</returns>
    [HttpGet("paginated")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    public async Task<ICommandResult> GetPaginate([FromQuery] PaginationAdopterParams paginationParams)
    {
        return await handler.GetPaginate(paginationParams);
    }

    /// <summary>
    /// Cria um adotante e associa a um animal.
    /// </summary>
    /// <param name="cmd">Dados do adotante a serem criados, incluindo endereço e telefones.</param>
    /// <returns>Retorna o resultado da operação, indicando sucesso ou falha.</returns>
    /// <response code="200">Adotante criado com sucesso.</response>
    /// <response code="400">Falha na validação dos dados do adotante.</response>
    /// <response code="500">Erro interno do servidor.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> Create([FromBody] CreateAdopterCommand cmd)
    {
        return await handler.CreateAdopter(cmd);
    }

    /// <summary>
    /// Busca um adotante pelo identificador único.
    /// </summary>
    /// <param name="id">Identificador do adotante.</param>
    /// <returns>Retorna o resultado da operação, incluindo os dados do adotante se encontrado.</returns>
    /// <response code="200">Adotante encontrado com sucesso.</response>
    /// <response code="404">Adotante não encontrado.</response>
    /// <response code="500">Erro interno do servidor.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> GetById(Guid id)
    {
        return await handler.GetById(id);
    }

    /// <summary>
    /// Exclui logicamente um adotante pelo identificador.
    /// </summary>
    /// <param name="id">Identificador único do adotante.</param>
    /// <returns>Retorna o resultado da operação, indicando sucesso ou falha.</returns>
    /// <response code="200">Adotante excluído com sucesso.</response>
    /// <response code="404">Adotante não encontrado.</response>
    /// <response code="500">Erro interno do servidor.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> Delete(Guid id)
    {
        return await handler.Delete(id);
    }

    /// <summary>
    /// Aprova a adoção de um animal, alterando o seu status para adotado.
    /// </summary>
    /// <returns>Resultado da aprovação</returns>
    [HttpPatch("status/adopted")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> ApproveAdoption([FromBody] ApproveAnimalAdoptionCommand cmd)
    {
        return await handler.ApproveAnimalAdoption(cmd);
    }

    /// <summary>
    /// Cancela a adoção de um animal, revertendo o status e registrando o motivo.
    /// </summary>
    /// <param name="cmd">Comando contendo o ID do animal, ID do adotante e o motivo do cancelamento.</param>
    /// <returns>Retorna o resultado da operação, indicando sucesso ou falha.</returns>
    /// <response code="200">Adoção cancelada com sucesso.</response>
    /// <response code="400">Dados inválidos ou inconsistentes.</response>
    /// <response code="404">Animal ou adotante não encontrado.</response>
    /// <response code="500">Erro interno do servidor.</response>
    [HttpPatch("status/canceled")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> CancelAdoption([FromBody] CancelAnimalAdoptionCommand cmd)
    {
        return await handler.CancelAnimalAdoption(cmd);
    }
}
