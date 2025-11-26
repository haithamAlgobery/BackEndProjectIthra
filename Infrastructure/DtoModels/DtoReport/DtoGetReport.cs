using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoReport
{
    public class DtoGetReport
    {
        public string Id { get; set; }
        public string Details { get; set; }
        public bool IsActive { get; set; }
        public string Title { get; set; }
        public string UserId { get; set; }

        public string ContentId { get; set; }
        public DateTime DateCreate { get; set; }


        public string TypeReportId { get; set; }

    
        public TypeReport? TypeReport { get; set; }
    }
}
