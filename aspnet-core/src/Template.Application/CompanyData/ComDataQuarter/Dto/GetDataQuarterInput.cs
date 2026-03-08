using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.Dto;

namespace Template.CompanyData.ComDataQuarter.Dto
{
    public class GetDataQuarterInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
