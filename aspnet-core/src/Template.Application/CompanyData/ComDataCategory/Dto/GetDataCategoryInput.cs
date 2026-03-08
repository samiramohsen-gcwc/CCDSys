using Template.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataCategory.Dto
{
    public class GetDataCategoryInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
