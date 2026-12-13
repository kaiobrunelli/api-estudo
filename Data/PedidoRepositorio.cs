using ApiEstudo.Models;

namespace ApiEstudo.Data;

// Guarda os pedidos numa lista em memória: some quando o app reinicia.
// Registrado como Singleton no Program.cs, então todas as requisições
// enxergam a mesma lista. Como ela só é lida (nunca alterada), não
// precisa de lock.
public class PedidoRepositorio
{
    private readonly IReadOnlyList<Pedido> _pedidos =
    [
        new(1,  "Ana",    "Teclado",   2, 150.00m, StatusPedido.Pago,      new DateOnly(2026, 11, 3)),
        new(2,  "Bruno",  "Mouse",     1,  80.00m, StatusPedido.Novo,      new DateOnly(2026, 11, 5)),
        new(3,  "Ana",    "Monitor",   1, 900.00m, StatusPedido.Enviado,   new DateOnly(2026, 11, 10)),
        new(4,  "Carla",  "Cadeira",   1, 650.00m, StatusPedido.Pago,      new DateOnly(2026, 11, 12)),
        new(5,  "Bruno",  "Headset",   1, 220.00m, StatusPedido.Cancelado, new DateOnly(2026, 11, 15)),
        new(6,  "Diego",  "Notebook",  1, 4200.00m, StatusPedido.Pago,     new DateOnly(2026, 11, 20)),
        new(7,  "Carla",  "Webcam",    2, 180.00m, StatusPedido.Enviado,   new DateOnly(2026, 11, 22)),
        new(8,  "Ana",    "Mousepad",  3,  35.00m, StatusPedido.Novo,      new DateOnly(2026, 11, 28)),
        new(9,  "Diego",  "Teclado",   1, 150.00m, StatusPedido.Enviado,   new DateOnly(2026, 12, 2)),
        new(10, "Eduarda","Monitor",   2, 900.00m, StatusPedido.Pago,      new DateOnly(2026, 12, 5)),
    ];

    public IEnumerable<Pedido> Todos() => _pedidos;
}
