using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.DTOs;
using OrderFlow.Application.Pedidos.Comandos;
using OrderFlow.Application.Pedidos.Consultas;
using System.Net.Mime;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class PedidosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PedidoResponse>> Criar([FromBody] CriarPedidoRequest request)
    {
        try
        {
            var comando = new CriarPedidoComando(request.EmailCliente, request.Itens);
            var resultado = await _mediator.Send(comando);
            return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Id }, resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Mensagem = ex.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PedidoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PedidoResponse>>> ObterTodos()
    {
        var consulta = new ObterTodosPedidosConsulta();
        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoResponse>> ObterPorId(Guid id)
    {
        var consulta = new ObterPedidoPorIdConsulta(id);
        var resultado = await _mediator.Send(consulta);
        
        if (resultado == null) return NotFound();
        
        return Ok(resultado);
    }
}
