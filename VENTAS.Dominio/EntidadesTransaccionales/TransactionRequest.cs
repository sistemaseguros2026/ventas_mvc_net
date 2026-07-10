namespace VENTAS.Dominio.EntidadesTransaccionales
{
    public class TransactionRequest
    {
        public string Usuario { get; set; }
        public string UsuarioId { get; set; }
       
    }

    public class TransactionEntityRequest<T> : TransactionRequest
    {
        public T Data { get; set; }
    }
}
