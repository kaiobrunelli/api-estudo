using ApiEstudo.Data;
using ApiEstudo.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiEstudo.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController(PedidoRepositorio repositorio) : ControllerBase
{
    // GET /api/pedidos?cliente=ana&status=Pago&valorMinimo=100
    // Lista os pedidos. Todos os filtros são opcionais.
    [HttpGet]
    public ActionResult<IEnumerable<Pedido>> Listar(
        [FromQuery] string? cliente,
        [FromQuery] StatusPedido? status,
        [FromQuery] decimal? valorMinimo)
    {
        var consulta = repositorio.Todos();

        if (!string.IsNullOrWhiteSpace(cliente))
            consulta = consulta.Where(p => p.Cliente.Contains(cliente, StringComparison.OrdinalIgnoreCase));

        if (status is not null)
            consulta = consulta.Where(p => p.Status == status);

        if (valorMinimo is not null)
            consulta = consulta.Where(p => p.Total >= valorMinimo);

        return Ok(consulta.OrderByDescending(p => p.Data).ToList());
    }

    // GET /api/pedidos/3
    // Busca um pedido pelo Id. Responde 404 se não existir.
    [HttpGet("{id:int}")]
    public ActionResult<Pedido> ObterPorId(int id)
    {
        var pedido = repositorio.Todos().FirstOrDefault(p => p.Id == id);
        return pedido is null ? NotFound(new { mensagem = $"Pedido {id} não encontrado." }) : Ok(pedido);
    }

    // GET /api/pedidos/resumo-por-cliente
    // Agrupa por cliente (ignorando cancelados) e soma os valores.
    [HttpGet("resumo-por-cliente")]
    public ActionResult<IEnumerable<ResumoCliente>> ResumoPorCliente()
    {
        var resumo = repositorio.Todos()
            .Where(p => p.Status != StatusPedido.Cancelado)
            .GroupBy(p => p.Cliente)
            .Select(g => new ResumoCliente(
                Cliente: g.Key,
                QuantidadePedidos: g.Count(),
                ValorTotal: g.Sum(p => p.Total),
                TicketMedio: Math.Round(g.Average(p => p.Total), 2),
                UltimoPedido: g.Max(p => p.Data)))
            .OrderByDescending(r => r.ValorTotal)
            .ToList();

        return Ok(resumo);
    }
}
