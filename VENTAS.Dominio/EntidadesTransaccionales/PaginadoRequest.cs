namespace VENTAS.Dominio.EntidadesTransaccionales
{
    public class PaginadoRequest
    {
        public string Usuario { get; set; }
        public long UsuarioId { get; set; }
    }


    public class PaginadoRequest<T> : PaginadoRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public T Data { get; set; }
    }
}
