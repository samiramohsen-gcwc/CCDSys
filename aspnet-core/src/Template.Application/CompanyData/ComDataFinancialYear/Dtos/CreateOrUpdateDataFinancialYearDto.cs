using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataFinancialYear.Dtos
{
    public class CreateOrUpdateDataFinancialYearDto : EntityDto<Guid>
    {
        public string Name { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
