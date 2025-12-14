using CoracoesPeludos.Classes.SocialMedia.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.SocialMedia;

[Route("api/social-media")]
[ApiController]
[Produces("application/json")]

public class SocialMediaController(SocialMediaHandler handler) : Controller
{

  /// <summary>
  /// Cria uma rede social.
  /// </summary>
  /// <param name="cmd">Dados para criação/edição da rede social.</param>
  /// <returns>
  /// Retorna o resultado da operação, indicando sucesso ou falha.
  /// </returns>
  /// <response code="200">Rede social criada com sucesso.</response>
  /// <response code="400">Requisição inválida. Verifique os dados enviados.</response>
  /// <response code="500">Erro interno do servidor.</response>
  [HttpPost]
  [ProducesResponseType(typeof(ICommandResult), 200)]
  [ProducesResponseType(400)]
  [ProducesResponseType(500)]
  public async Task<ICommandResult> Create([FromBody] CreateEditSocialMediaCommand cmd)
  {
    return await handler.Create(cmd);
  }

  /// <summary>
  /// Atualiza uma rede social existente.
  /// </summary>
  /// <param name="id">Identificador único da rede social a ser atualizada.</param>
  /// <param name="cmd">Dados para atualização da rede social.</param>
  /// <returns>
  /// Retorna o resultado da operação, indicando sucesso ou falha.
  /// </returns>
  /// <response code="200">Rede social atualizada com sucesso.</response>
  /// <response code="400">Requisição inválida. Verifique os dados enviados.</response>
  /// <response code="404">Rede social não encontrada.</response>
  /// <response code="500">Erro interno do servidor.</response>
  [HttpPut("{id}")]
  [ProducesResponseType(typeof(ICommandResult), 200)]
  [ProducesResponseType(400)]
  [ProducesResponseType(404)]
  [ProducesResponseType(500)]
  public async Task<ICommandResult> Update([FromRoute] Guid id, [FromBody] CreateEditSocialMediaCommand cmd)
  {
    cmd.Id = id;
    return await handler.Update(cmd);
  }

  /// <summary>
  /// Remove logicamente uma rede social existente.
  /// </summary>
  /// <param name="id">Identificador único da rede social a ser removida.</param>
  /// <returns>
  /// Retorna o resultado da operação, indicando sucesso ou falha.
  /// </returns>
  /// <response code="200">Rede social removida com sucesso.</response>
  /// <response code="404">Rede social não encontrada.</response>
  /// <response code="500">Erro interno do servidor.</response>
  [HttpDelete("{id}")]
  [ProducesResponseType(typeof(ICommandResult), 200)]
  [ProducesResponseType(404)]
  [ProducesResponseType(500)]
  public async Task<ICommandResult> Delete([FromRoute] Guid id)
  {
    return await handler.Delete(id);
  }

}
