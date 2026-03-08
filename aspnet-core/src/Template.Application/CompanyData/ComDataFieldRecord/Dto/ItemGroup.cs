using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataFieldRecord.Dto
{
    public class ItemGroup
    {
        public string Type { get; set; }
        public List<DataFieldRecordDto> Records { get; set; }
    }
}
