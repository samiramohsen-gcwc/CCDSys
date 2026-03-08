using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Reporting.Drawing;

namespace Template.CompanyData
{
    [Table("DataFinancialYear")]
    public class DataFinancialYear : FullAuditedAggregateRoot<Guid>
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public DateTime DateFrom { get; set; }

        [Required]
        public DateTime DateTo { get; set; }
        public virtual ICollection<DataFieldRecord> DataFieldRecords { get; set; }

        public void Update(DataFinancialYear fld)
        {
            Name = fld.Name;
            DateFrom = fld.DateFrom;
            DateTo = fld.DateTo;
        }
    }
}
