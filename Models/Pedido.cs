namespace ApiEstudo.Models;

public enum StatusPedido
{
    Novo,
    Pago,
    Enviado,
    Cancelado
}

public record Pedido(
    int Id,
    string Cliente,
    string Produto,
    int Quantidade,
    decimal PrecoUnitario,
    StatusPedido Status,
    DateOnly Data)
{
    public decimal Total => Quantidade * PrecoUnitario;
}

public record ResumoCliente(
    string Cliente,
    int QuantidadePedidos,
    decimal ValorTotal,
    decimal TicketMedio,
    DateOnly UltimoPedido);
