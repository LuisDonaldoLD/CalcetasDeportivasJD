using Microsoft.JSInterop;
using CalcetasDeportivasJD.Data;
using CalcetasDeportivasJD.Models;
using Microsoft.EntityFrameworkCore;

namespace CalcetasDeportivasJD.Services
{
    public class CarritoService
    {
        private readonly IJSRuntime _js;
        private readonly AppDbContext _db;
        private string? _sessionId;

        public CarritoService(IJSRuntime js, AppDbContext db)
        {
            _js = js;
            _db = db;
        }

        public async Task<string> GetSessionIdAsync()
        {
            if (_sessionId == null)
            {
                _sessionId = await _js.InvokeAsync<string>("localStorage.getItem", "carrito_session");
                if (string.IsNullOrEmpty(_sessionId))
                {
                    _sessionId = Guid.NewGuid().ToString();
                    await _js.InvokeVoidAsync("localStorage.setItem", "carrito_session", _sessionId);
                }
            }
            return _sessionId;
        }

        public async Task AgregarProductoAsync(int productoId, int cantidad = 1)
        {
            var sessionId = await GetSessionIdAsync();
            var existente = await _db.CarritoItems
                .FirstOrDefaultAsync(c => c.SessionId == sessionId && c.ProductoId == productoId);

            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                var item = new CarritoItem
                {
                    ProductoId = productoId,
                    Cantidad = cantidad,
                    SessionId = sessionId
                };
                _db.CarritoItems.Add(item);
            }
            await _db.SaveChangesAsync();
        }

        public async Task<List<CarritoItem>> ObtenerItemsAsync()
        {
            var sessionId = await GetSessionIdAsync();
            return await _db.CarritoItems
                .Include(c => c.Producto)
                .Where(c => c.SessionId == sessionId)
                .ToListAsync();
        }

        public async Task EliminarItemAsync(int itemId)
        {
            var item = await _db.CarritoItems.FindAsync(itemId);
            if (item != null)
            {
                _db.CarritoItems.Remove(item);
                await _db.SaveChangesAsync();
            }
        }

        public async Task VaciarCarritoAsync()
        {
            var sessionId = await GetSessionIdAsync();
            var items = await _db.CarritoItems.Where(c => c.SessionId == sessionId).ToListAsync();
            _db.CarritoItems.RemoveRange(items);
            await _db.SaveChangesAsync();
        }

        public async Task<Pedido> ConfirmarCompraAsync(string cliente, string email, string? telefono = null)
        {
            var sessionId = await GetSessionIdAsync();
            var itemsCarrito = await _db.CarritoItems
                .Include(c => c.Producto)
                .Where(c => c.SessionId == sessionId)
                .ToListAsync();

            if (!itemsCarrito.Any())
                throw new InvalidOperationException("El carrito está vacío");

            var pedido = new Pedido
            {
                Cliente = cliente,
                Email = email,
                Telefono = telefono,
                FechaPedido = DateTime.UtcNow,
                Estado = "Pendiente",
                Total = itemsCarrito.Sum(i => (i.Producto?.Precio ?? 0) * i.Cantidad)
            };

            pedido.Items = itemsCarrito.Select(item => new PedidoItem
            {
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = item.Producto?.Precio ?? 0
            }).ToList();

            _db.Pedidos.Add(pedido);
            _db.CarritoItems.RemoveRange(itemsCarrito);
            await _db.SaveChangesAsync();

            return pedido;
        }
    }
}

