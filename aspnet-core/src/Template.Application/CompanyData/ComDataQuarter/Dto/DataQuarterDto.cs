using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataQuarter.Dto
{
    public class DataQuarterDto : EntityDto<Guid>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
