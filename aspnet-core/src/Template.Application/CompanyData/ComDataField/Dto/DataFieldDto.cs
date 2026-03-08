using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataField.Dto
{
    public class DataFieldDto : EntityDto<Guid>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid? SourceId { get; set; }
        public string SourceName { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public Guid? UnitId { get; set; }
        public string UnitName { get; set; }
        public DataType TypeId { get; set; }
        public string Type
        {
            get
            {
                 return this.TypeId.ToFriendlyString();
            }
        }
    }
}
