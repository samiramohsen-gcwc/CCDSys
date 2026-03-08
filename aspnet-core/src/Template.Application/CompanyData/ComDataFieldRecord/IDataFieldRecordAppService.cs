using App.Application.Services.Dto;
using App.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataFieldRecord.Dto;

namespace Template.CompanyData.ComDataFieldRecord
{
    public interface IDataFieldRecordAppService : IApplicationService
    {
        Task<PagedResultDto<DataFieldRecordDto>> GetDataFieldRecords(GetDataFieldRecordInput input);
        Task<CreateOrUpdateDataFieldRecordDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateDataFieldRecordDto> CreateOrEdit(CreateOrUpdateDataFieldRecordDto input);
        Task Delete(EntityDto<Guid> input);
    }
}
