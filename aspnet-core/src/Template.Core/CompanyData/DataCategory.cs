using App.Domain.Entities.Auditing;
using Template.Authorization.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData
{
    [Table("DataCategory")]
    public class DataCategory : FullAuditedAggregateRoot<Guid, User>
    {
        public string Name { get; set; }
        public virtual ICollection<DataField> DataFields { get; set; }

        public void Update(DataCategory cat)
        {
            Name = cat.Name;
        }
    }
}
