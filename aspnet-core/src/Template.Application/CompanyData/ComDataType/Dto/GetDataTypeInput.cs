using Template.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataType.Dto
{
    public class GetDataTypeInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
