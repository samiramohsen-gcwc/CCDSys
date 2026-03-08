using App.Domain.Entities.Auditing;
using Template.Authorization.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Template.CompanyData
{
    [Table("DataField")]
    public class DataField : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }

        [Required]
        public Guid? CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual DataCategory Category { get; set; }

        [Required]
        public Guid? UnitId { get; set; }
        [ForeignKey("UnitId")]
        public virtual DataUnit Unit { get; set; }

        public Guid? SourceId { get; set; }
        [ForeignKey("SourceId")]
        public virtual DataSource Source { get; set; }

        [Required]
        public DataType TypeId { get; set; }
        //[ForeignKey("TypeId")]
        //public virtual DataType Type { get; set; }

        public virtual ICollection<DataFieldRecord> DataFieldRecords { get; set; }

        public void Update(DataField fld)
        {
            Name = fld.Name;
            Description = fld.Description;
            CategoryId = fld.CategoryId;
            TypeId = fld.TypeId;  
            UnitId = fld.UnitId;
            SourceId = fld.SourceId;
        }

    }
}
