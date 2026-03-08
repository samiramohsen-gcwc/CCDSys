using Template.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataField.Dto
{
    public class GetDataFieldInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }

        public Guid? CategoryId { get; set; }
        public int? TypeId { get; set; }
        public Guid? SourceId { get; set; }
        public Guid? UnitId { get; set; }
    }
}
