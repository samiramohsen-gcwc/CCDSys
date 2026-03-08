using System;
using Template.Dto;

namespace Template.CompanyData.ComDataFieldRecord.Dto
{
    public class GetDataFieldRecordInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
        public Guid? FinancialYear { get; set; }
        public int Month { get; set; }
        public Guid? CategoryId { get; set; }
        public int? TypeId { get; set; }
        public Guid? UnitId { get; set; }
        public int Quarter { get; set; }
    }
}
