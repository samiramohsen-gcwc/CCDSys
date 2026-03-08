using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Template.Authorization.Users;

namespace Template.CompanyData
{
    [Table("DataSource")]
    public class DataSource : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public string Name { get; set; }
        public virtual ICollection<DataField> DataFields { get; set; }

        public void Update(DataSource src)
        {
            Name = src.Name;
        }
    }
}