using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.Dto;

namespace Template.CompanyData.ComDataFinancialYear.Dtos
{
    public class GetDataFinancialYearInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}