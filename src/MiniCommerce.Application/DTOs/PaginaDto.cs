namespace MiniCommerce.Application.DTOs;

public class PaginaDto<T>
{
    public IEnumerable<T> Itens { get; set; } = [];
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalItens { get; set; }
    public int TotalPaginas { get; set; }
}
