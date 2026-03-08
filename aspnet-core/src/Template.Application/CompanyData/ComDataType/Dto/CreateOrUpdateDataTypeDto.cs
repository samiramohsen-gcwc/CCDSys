using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataType.Dto
{
    public class CreateOrUpdateDataTypeDto : EntityDto<Guid?>
    {
        
        public string Name { get; set; }
    }
}
