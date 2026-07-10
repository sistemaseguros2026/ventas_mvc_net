using System;
using System.Collections.Generic;


namespace VENTAS.Dominio.EntidadesTransaccionales
{
    public class TransactionResponse
    {

        public string Message { get; set; }
        public List<string> Messages { get; set; }

        public bool StateResult { get; set; }
        public bool StateError { get; set; }

        public string Data { get; set; }

        public int StatusCode { get; set; }
        public void SetError() {
            this.StateResult = false;
            this.StateError = true;
            this.StatusCode = 500;
        }
    }
    public class TransactionEntityResponse<T> : TransactionResponse
    {
        public T Data { get; set; }

    }
}
