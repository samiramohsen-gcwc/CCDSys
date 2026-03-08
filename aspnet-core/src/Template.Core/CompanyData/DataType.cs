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
    #region Commented
    //[Table("DataType")]
    //public class DataType : FullAuditedEntity<Guid, User>
    //{
    //    public string Name { get; set; }
    //    public virtual ICollection<DataField> DataFields { get; set; }
    //    public void Update(DataType cat)
    //    {
    //        Name = cat.Name;
    //    }

    //} 
    #endregion

    public enum DataType
    {
        Monthly = 1,
        Quarterly = 2,
        Yearly = 3
    }

    public static class DataTypeExtensions
    {
        public static string ToFriendlyString(this DataType sh)
        {
            switch (sh)
            {
                case DataType.Monthly:
                    return "شهريا";
                case DataType.Quarterly:
                    return "كل 3 اشهر";
                case DataType.Yearly:
                    return "سنويا";
                default:
                    return "Wrong Type";
            }
        }
    }
}
