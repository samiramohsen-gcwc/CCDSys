using App.Application.Services.Dto;
using App.Application.Services;
using Template.CompanyData.ComDataField.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataType.Dto;

namespace Template.CompanyData.ComDataType
{
    public interface IDataTypeAppService : IApplicationService
    {
        Task<PagedResultDto<DataTypeDto>> GetDataTypes(GetDataTypeInput input);
        //Task<CreateOrUpdateDataTypeDto> GetForEdit(EntityDto<Guid> input);
        //Task<CreateOrUpdateDataTypeDto> CreateOrEdit(CreateOrUpdateDataTypeDto input);
        //Task Delete(EntityDto<Guid> input);
    }
}
