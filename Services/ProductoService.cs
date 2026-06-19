using System.Net.Http.Json;

public class ProductoService
{
    private readonly HttpClient http;

    public ProductoService(HttpClient http)
    {
        this.http = http;
    }

    // GET
    public async Task<List<Producto>?> ObtenerProductos()
    {
        return await http.GetFromJsonAsync<List<Producto>>("products");
    }

    // POST
    public async Task<Producto?> CrearProducto(Producto producto)
    {
        var response = await http.PostAsJsonAsync("products", producto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Producto>();
    }

    // PUT
    public async Task<bool> ModificarProducto(int id, Producto producto)
    {
        var response = await http.PutAsJsonAsync(
            $"products/{id}",
            producto);

        return response.IsSuccessStatusCode;
    }

    // DELETE
    public async Task<bool> EliminarProducto(int id)
    {
        var response = await http.DeleteAsync($"products/{id}");

        return response.IsSuccessStatusCode;
    }
}