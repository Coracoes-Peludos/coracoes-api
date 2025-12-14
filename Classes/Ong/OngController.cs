using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Ong
{
    [Route("api/organizations")]
    [ApiController]
    [Produces("application/json")]
    public class OngController(OngHandler handler) : ControllerBase
    {
        /// <summary>
        /// Recupera uma ONG pelo ‘ID’.
        /// </summary>
        /// <param name="id">‘ID’ da ONG</param>
        /// <returns>Retorna um ICommandResult com os detalhes da ONG</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> GetById([FromRoute] Guid id)
        {
            return await handler.GetOngByID(id);
        }

        /// <summary>
        /// Recupera ONGs de forma paginada com possibilidade de busca.
        /// </summary>
        /// <param name="paginationParams">Parâmetros de paginação e busca</param>
        /// <returns>Retorna um ICommandResult com as ONGs paginadas</returns>
        [HttpGet("paginated")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> GetPaginate([FromQuery] PaginationOngParams paginationParams)
        {
            return await handler.GetPaginate(paginationParams);
        }

        /// <summary>
        /// Recupera todas as ONGs.
        /// </summary>
        /// <returns>Retorna um ICommandResult contendo uma lista de ONGs</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> GetAll()
        {
            return await handler.GetAll();
        }

        [HttpGet("active-ongs-with-pets")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> GetActiveOngsWithAvailablePets()
        {
            return await handler.GetActiveOngsWithAvailablePetsAsync();
        }

        /// <summary>
        /// Cria uma ONG.
        /// </summary>
        /// <param name="cmd">Comando com os dados da ONG a ser criada</param>
        /// <returns>Retorna um ICommandResult com a ONG criada</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ICommandResult), 201)]
        public async Task<ICommandResult> Create([FromBody] CreateOngCommand cmd)
        {
            return await handler.Create(cmd);
        }

        /// <summary>
        /// Atualiza os dados de uma ONG existente.
        /// </summary>
        /// <param name="cmd">Comando com os dados atualizados</param>
        /// <returns>Retorna um ICommandResult indicando sucesso ou falha</returns>
        [HttpPut]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> Update([FromForm] UpdateOngCommand cmd)
        {
            return await handler.Edit(cmd);
        }

        /// <summary>
        /// Ativa ou inativa uma ONG e registra o motivo, se aplicável.
        /// </summary>
        /// <param name="cmd">Comando com status desejado e motivo de inativação</param>
        /// <returns>Retorna um ICommandResult indicando sucesso ou falha</returns>
        [HttpPatch("activation-status")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> SetOngActiveStatusAsync(
            [FromBody] ActiveOngStatusCommand cmd)
        {
            return await handler.EnableDisableOngStatusAsync(cmd);
        }

        /// <summary>
        /// Exclui logicamente uma ONG, registrando o motivo.
        /// </summary>
        /// <param name="id">ID da ONG a ser excluída</param>
        /// <returns>Retorna um ICommandResult indicando sucesso ou falha</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> DeleteOngAsync([FromRoute] Guid id)
        {
            return await handler.Delete(id);
        }

        /// <summary>
        /// Aprova ou rejeita uma ONG, gerando código de acesso se aprovada.
        /// </summary>
        /// <param name="id">ID da ONG</param>
        /// <param name="cmd">Comando contendo status de aprovação e, se rejeitada, o motivo</param>
        /// <returns>Retorna um ICommandResult indicando sucesso ou falha da operação</returns>
        [HttpPatch("approval")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        [ProducesResponseType(typeof(ICommandResult), 400)]
        public async Task<ICommandResult> ApproveOngAsync([FromBody] ApproveOngCommand cmd)
        {
            if (cmd.OngId == Guid.Empty)
            {
                return new CommandResult(false, "ID da ONG inválido.", null);
            }

            return await handler.ApproveOngAccess(cmd);
        }

        /// <summary>
        /// Recupera todos os endereços das ONGs.
        /// </summary>
        /// <returns>Retorna um ICommandResult contendo uma lista de endereços de ONGs</returns>
        [HttpGet("addresses")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> GetAllOngAddresses()
        {
            return await handler.GetAllOngAddresses();
        }

        [HttpGet("addresses/{ongId:guid}")]
        [ProducesResponseType(typeof(ICommandResult), 200)]
        public async Task<ICommandResult> GetAllOngAddressesByOngId(Guid ongId)
        {
            return await handler.GetAllOngAddressesByOngId(ongId);
        }


        [HttpGet("verify-access")]
        public async Task<CommandResult> VerifyOngAccess([FromQuery] Guid id_ong, [FromQuery] string codigo)
        {
            if (id_ong == Guid.Empty || string.IsNullOrWhiteSpace(codigo))
            {
                return new CommandResult(false, "ONG não encontrada no banco de dados.", null);
            }

            return await handler.VerifyOng(id_ong, codigo);
        }

        [HttpPost("define-password")]
        public async Task<CommandResult> DefinePassword([FromBody] OngSetPassword cmd)
        {
            if (cmd.OngId == Guid.Empty || string.IsNullOrWhiteSpace(cmd.Codigo))
            {
                return new CommandResult(false, "ONG não encontrada no banco de dados.", null);
            }

            return await handler.DefinePassword(cmd);
        }
    }
}
