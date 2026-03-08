using Template.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataField.Dto
{
    public class GetDataFieldFilter : PagedAndSortedInputDto
    {
        public int TypeId { get; set; }

        public Guid? CategoryId { get; set; } 
    }
}
