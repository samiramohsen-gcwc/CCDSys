using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.Dto;

namespace Template.CompanyData.ComDataFieldRecord.Dto
{
    public class GetDataFieldRecordFilter : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
        public Guid? FinancialYear { get; set; }
        public int Month {  get; set; }
        public Guid? CategoryId { get; set; }
    }
}

