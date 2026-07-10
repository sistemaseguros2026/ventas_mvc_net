using System.Collections.Generic;

namespace VENTAS.Dominio.EntidadesTransaccionales
{
    public class Paginado<T>
    {
        public ICollection<T> Data { get; set; }

        private int pageSize { get; set; }
        private int totalRows { get; set; }

       

        public int TotalRows
        {
            get { return totalRows; }
            set { totalRows = value; }
        }
        public int TotalPages
        {
            get
            {
                var result = totalRows > 0 ? ((totalRows / pageSize) + ((totalRows % pageSize) > 0 ? 1 : 0)) : 0;
                return result;
            }
            set { pageSize = value; }

        }
       

    }
    public class PaginadoResponse<T>
    {
        public bool StateResult { get; set; }
        public bool StateError { get; set; }
        public string Message { get; set; }
        public int StatusCode { get; set; }
        public void SetError()
        {
            this.StateResult = false;
            this.StatusCode = 500;
            this.StateError = true;
        }
        public Paginado<T> Data { get; set; }

    }
}

