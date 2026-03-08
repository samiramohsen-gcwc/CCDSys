using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.Authorization.Users;

namespace Template.CompanyData
{
    [Table("DataUnit")]
    public class DataUnit : FullAuditedAggregateRoot<Guid, User>
    {
        public string Name { get; set; }
        public virtual ICollection<DataField> DataFields { get; set; }

        public void Update(DataUnit unt)
        {
            Name = unt.Name;
        }
    }
}
