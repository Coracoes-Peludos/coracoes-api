using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Classes.Phone.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Phone;

[Route("api/phones")]
[ApiController]
[Produces("application/json")]
public class PhoneController(PhoneHandler handler) : Controller
{

  /// <summary>
  /// Retorna todos os telefones associados a uma ONG específica.
  /// </summary>
  /// <param name="entityId">Identificador único da ONG.</param>
  /// <returns>Lista de telefones vinculados à ONG.</returns>
  /// <response code="200">Retorna a lista de telefones da ONG.</response>
  /// <response code="404">Nenhum telefone encontrado para a ONG.</response>
  [HttpGet("{entityId}")]
  [ProducesResponseType(typeof(IEnumerable<PhoneClass>), 200)]
  [ProducesResponseType(typeof(ICommandResult), 404)]
  public async Task<ICommandResult> GetAll([FromRoute] Guid entityId)
  {
    return await handler.GetListPhonesByEntityId(entityId);
  }

  /// <summary>
  /// Cria um telefone.
  /// </summary>
  /// <param name="cmd">Dados necessários para criar o telefone.</param>
  /// <returns>Resultado da operação com sucesso ou falha.</returns>
  /// <response code="200">Telefone criado com sucesso.</response>
  /// <response code="400">Erro de validação nos dados enviados.</response>
  [HttpPost]
  [ProducesResponseType(typeof(ICommandResult), 200)]
  [ProducesResponseType(typeof(ICommandResult), 400)]
  public async Task<ICommandResult> Create([FromBody] CreateEditPhoneCommand cmd)
  {
    return await handler.Create(cmd);
  }

  /// <summary>
  /// Atualiza os dados de um telefone existente.
  /// </summary>
  /// <param name="id">Identificador único do telefone a ser atualizado.</param>
  /// <param name="cmd">Dados do telefone que serão atualizados.</param>
  /// <returns>Resultado da operação de atualização.</returns>
  /// <response code="200">Telefone atualizado com sucesso.</response>
  /// <response code="400">Erro de validação nos dados enviados.</response>
  /// <response code="404">Telefone não encontrado.</response>
  [HttpPut("{id}")]
  [ProducesResponseType(typeof(ICommandResult), 200)]
  [ProducesResponseType(typeof(ICommandResult), 400)]
  [ProducesResponseType(typeof(ICommandResult), 404)]
  public async Task<ICommandResult> Update([FromRoute] Guid id,
    [FromBody] CreateEditPhoneCommand cmd)
  {
    cmd.Id = id;
    return await handler.Update(cmd);
  }

  /// <summary>
  /// Remove um telefone pelo seu identificador.
  /// </summary>
  /// <param name="id">Identificador único do telefone.</param>
  /// <returns>Resultado da operação de exclusão.</returns>
  /// <response code="200">Telefone deletado com sucesso.</response>
  /// <response code="404">Telefone não encontrado.</response>
  [HttpDelete("{id}")]
  [ProducesResponseType(typeof(ICommandResult), 200)]
  [ProducesResponseType(typeof(ICommandResult), 404)]
  public async Task<ICommandResult> Delete([FromRoute] Guid id)
  {
    return await handler.Delete(id);
  }
}
