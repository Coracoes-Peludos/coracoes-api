using CoracoesPeludos.Classes.File.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.File;

[Route("api/file")]
[ApiController]
[Produces("application/json")]
public class FileController(FileHandler handler) : ControllerBase
{
    /// <summary>
    /// Faz ‘upload’ de uma imagem e a associa a um post.
    /// </summary>
    /// <param name="model">Dados do formulário, incluindo o ID do post e o arquivo.</param>
    [HttpPost("upload-image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ICommandResult?> UploadImage([FromForm] CreateFileCommand model)
    {
        return await handler.UploadAndSaveAsync(model.File, model.PostId, model.entityType);
    }
}
