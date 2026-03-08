using App.Domain.Entities.Auditing;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData
{
    public class DataFieldRecord : FullAuditedAggregateRoot<Guid>
    {
        public string? Notes { get; set; }

        [Required]
        public Guid FinancialYearId { get; set; }
        [ForeignKey("FinancialYearId")]
        public DataFinancialYear FinancialYear { get; set; }

        public Months DataMonth {  get; set; }

        [Required]
        public string Value { get; set; }
        public Quarter? Quarter { get; set; }

        [Required]
        public Guid? FieldId { get; set; }
        [ForeignKey("FieldId")]
        public DataField Field { get; set; }
        public void Update(DataFieldRecord fld)
        {
            FinancialYearId = fld.FinancialYearId;
            Value = fld.Value;
            Quarter = fld.Quarter;
            Notes = fld.Notes;
            FieldId = fld.FieldId;
            DataMonth = fld.DataMonth;
        }
    }
}
