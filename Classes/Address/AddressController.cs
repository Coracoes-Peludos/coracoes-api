using CoracoesPeludos.Classes.Address.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Address
{
    [Route("api/address")]
    [ApiController]
    [Produces("application/json")]
    public class AddressController(AddressHandler handler)
    {
        /// <summary>
        /// Obtém a lista de endereços vinculados a uma entidade.
        /// </summary>
        /// <param name="entityId">Identificador único da entidade.</param>
        /// <returns>Retorna a lista de endereços da entidade.</returns>
        /// <response code="200">Lista de endereços recuperada com sucesso.</response>
        /// <response code="404">Nenhum endereço vinculado à entidade foi encontrado.</response>
        /// <response code="500">Erro interno do servidor.</response>
        [HttpGet("{entityId}")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ICommandResult> GetAll([FromRoute] Guid entityId)
        {
            return await handler.GetListAddressByEntityId(entityId);
        }

        /// <summary>
        /// Cria um novo endereço.
        /// </summary>
        /// <param name="obj">Dados do endereço a ser criado.</param>
        /// <returns>Retorna o resultado da operação, indicando sucesso ou falha.</returns>
        /// <response code="200">Endereço criado com sucesso.</response>
        /// <response code="400">Falha na validação dos dados do endereço.</response>
        /// <response code="500">Erro interno do servidor.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<ICommandResult> Create([FromBody] CreateEditAddressCommand obj)
        {
            return await handler.Create(obj);
        }

        /// <summary>
        /// Atualiza um endereço existente.
        /// </summary>
        /// <param name="id">Identificador único do endereço a ser atualizado.</param>
        /// <param name="obj">Dados atualizados do endereço.</param>
        /// <returns>Retorna o resultado da operação, indicando sucesso ou falha.</returns>
        /// <response code="200">Endereço atualizado com sucesso.</response>
        /// <response code="400">Falha na validação dos dados do endereço.</response>
        /// <response code="404">Endereço não encontrado.</response>
        /// <response code="500">Erro interno do servidor.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ICommandResult> Update([FromRoute] Guid id, [FromBody] CreateEditAddressCommand obj)
        {
            obj.Id = id;
            return await handler.Update(obj);
        }

        /// <summary>
        /// Remove logicamente um endereço.
        /// </summary>
        /// <param name="id">Identificador único do endereço a ser removido.</param>
        /// <returns>Retorna o resultado da operação, indicando sucesso ou falha.</returns>
        /// <response code="200">Endereço excluído com sucesso.</response>
        /// <response code="404">Endereço não encontrado.</response>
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
}
