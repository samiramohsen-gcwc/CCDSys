using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataSource.Dto;

namespace Template.CompanyData.ComDataSource
{
    public interface IDataSourceAppService : IApplicationService
    {
        Task<PagedResultDto<DataSourceDto>> GetDataSources(GetDataSourceInput input);
        Task<CreateOrUpdateDataSourceDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateDataSourceDto> CreateOrEdit(CreateOrUpdateDataSourceDto input);
        Task Delete(EntityDto<Guid> input);
    }
}
