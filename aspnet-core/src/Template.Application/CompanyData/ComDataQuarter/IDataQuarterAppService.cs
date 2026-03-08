using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataQuarter.Dto;
using Template.CompanyData.ComDataType.Dto;

namespace Template.CompanyData.ComDataQuarter
{
    public interface IDataQuarterAppService : IApplicationService
    {
        Task<PagedResultDto<DataQuarterDto>> GetDataQuarters(GetDataQuarterInput input);
        
    }
}
