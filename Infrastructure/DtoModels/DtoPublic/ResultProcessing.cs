using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoPublic
{
    public class ResultProcessing<GetData>  :IResultProcessing<GetData> where GetData : class
    {
        public string Message { get; set; }
        public bool IsSccess { get; set; }
        public GetData Data { get; set; }
    }
}
