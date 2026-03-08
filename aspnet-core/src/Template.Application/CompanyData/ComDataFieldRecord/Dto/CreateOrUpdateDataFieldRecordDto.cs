using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataFieldRecord.Dto
{
    public class CreateOrUpdateDataFieldRecordDto : EntityDto<Guid?>
    {
        public Guid DataFieldId { get; set; }
        public string DataTypeId { get; set; }
        public Guid? DataCategoryId { get; set; }
        public Guid DataFinancialYear { get; set; }
        public int DataMonth { get; set; }
        public string Value { get; set; }
        public string Note { get; set; }
        public int Quarter { get; set; }
    }
}
