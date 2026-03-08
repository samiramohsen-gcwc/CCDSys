using App.Application.Services.Dto;
using System;

namespace Template.CompanyData.ComDataFieldRecord.Dto
{
    public class DataFieldRecordDto : EntityDto<Guid>
    {
        public Guid DataFieldId { get; set; }
        public string DataFieldName { get; set; }
        public Guid DataCategoryId { get; set; }
        public string DataCategoryName { get; set; }
        public Guid DataUnitId { get; set; }
        public string DataUnitName { get; set; }
        public DataType DataTypeId { get; set; }
        public string DataTypeName { get; set; }
        public Guid DataFinancialYear { get; set; }
        public string DataFinancialYearText { get; set; }
        public int DataMonth { get; set; }
        public string DataMonthText { get; set; }
        public string Year { get; set; }
        public string  Value { get; set; }  
        public string Note { get; set; }
        public Quarter Quarter { get; set; }
        public string QuarterName { get; set; }

        public long CreatedUserId { get; set; }
        public string CreatedUserName { get; set; }
    }
}
