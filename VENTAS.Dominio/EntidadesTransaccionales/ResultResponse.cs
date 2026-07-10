using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.EntidadesTransaccionales
{
    public class ResultResponse
    {
        public ResultResponse()
        {
            this.StateResult = true;
            this.StatusCode = 200;
        }
        public bool StateResult { get; set; }
        public string Message { get; set; }
        public int StatusCode { get; set; }
        public bool StateError { get; set; }

        public void SetError()
        {
            this.StateResult = false;
            this.StatusCode = 500;
            this.StateError = true;
        }

    }
    public class ResultEntityResponse<T> : ResultResponse
    {
        public ResultEntityResponse()
        {
            var iList=typeof(T).GetInterface("IEnumerable");
            if (iList == null)
            {
                this.Data = Activator.CreateInstance<T>();
            }
            //else
            //{
            //    this.Data = Activator.CreateInstance<T>();
            //}
            
        }
        public T Data { get; set; }

    }
}
