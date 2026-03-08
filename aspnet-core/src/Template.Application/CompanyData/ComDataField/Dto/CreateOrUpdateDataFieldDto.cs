using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataField.Dto
{
    public class CreateOrUpdateDataFieldDto : EntityDto<Guid?>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid? SourceId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? UnitId { get; set; }
        public string TypeId { get; set; }
    }
}
