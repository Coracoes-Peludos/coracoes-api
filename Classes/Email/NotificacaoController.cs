using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Email;

[ApiController]
[Route("api/[controller]")]
public class NotificacaoController(IEmailService emailService) : ControllerBase
{
    [HttpPost("enviar")]
    public async Task<IActionResult> EnviarEmail([FromQuery] EmailRequest request)
    {
        await emailService.SendOngApprovalEmailAsync(
            request.Destinatario,
            request.NomeOng,
            request.CodigoAcesso,
            request.LinkLogin
        );

        return Ok("Email enviado!");
    }

    [HttpPost("enviar-rejeicao")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> EnviarEmailRejeicao([FromForm] EmailRejeicaoRequest request)
    {
        await emailService.SendOngRejectionEmailAsync(
            request.Destinatario,
            request.Motivo,
            request.NomeOng
        );

        return Ok("Email de rejeição enviado!");
    }

    [HttpPost("enviar-ativacao")]
    [Consumes("application/json")]
    public async Task<IActionResult> EnviarEmailAtivacao([FromQuery] EmailAtivacaoRequest request)
    {
        await emailService.SendOngEnableEmailAsync(
            request.Destinatario,
            request.NomeOng
        );

        return Ok("Email de ativação enviado!");
    }

    [HttpPost("enviar-desativacao")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> EnviarEmailDesativacao([FromQuery] EmailDesativacaoRequest request)
    {
        await emailService.SendOngDisableEmailAsync(
            request.Destinatario,
            request.NomeOng,
            request.Motivo
        );

        return Ok("Email de desativação enviado!");
    }
}


// DTO que vai virar inputs no Swagger
public class EmailRequest
{
    public string Destinatario { get; set; } = string.Empty;
    public string NomeOng { get; set; } = string.Empty;
    public string CodigoAcesso { get; set; } = string.Empty;
    public string LinkLogin { get; set; } = string.Empty;
}

public class EmailRejeicaoRequest
{
    public string Destinatario { get; set; } = string.Empty;
    public string NomeOng { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
}

public class EmailAtivacaoRequest
{
    public string Destinatario { get; set; } = string.Empty;
    public string NomeOng { get; set; } = string.Empty;

}

public class EmailDesativacaoRequest
{
    public string Destinatario { get; set; } = string.Empty;
    public string NomeOng { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
}


