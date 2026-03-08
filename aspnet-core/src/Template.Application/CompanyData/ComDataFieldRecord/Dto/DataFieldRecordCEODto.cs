using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataFieldRecord.Dto
{
    public class DataFieldRecordCEODto : EntityDto<Guid>
    {
        public Guid DataFieldId { get; set; }
        public string DataFieldName { get; set; }
        public Guid DataUnitId { get; set; }
        public string DataUnitName { get; set; }
        public DataType DataTypeId { get; set; }
        public string DataTypeName { get; set; }
        public string Value { get; set; }
        public string FinanicialYear { get; set; }
    }
}