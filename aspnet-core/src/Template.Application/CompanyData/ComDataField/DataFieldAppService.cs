using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using AutoMapper.Internal.Mappers;
using Template.CompanyData.ComDataCategory;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataField.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataField
{
    public class DataFieldAppService : TemplateAppServiceBase, IDataFieldAppService
    {
        private readonly IRepository<DataField, Guid> _DataFieldRepository;
        //private readonly IRepository<DataType, Guid> _DataTypeRepository;
        private readonly IRepository<DataFieldRecord, Guid> _DataFieldRecordRepository;

        public DataFieldAppService(IRepository<DataField, Guid> dataFieldRepository, 
                                   IRepository<DataFieldRecord, Guid> dataFieldRecordRepository
                                   /*IRepository<DataType, Guid> dataTypeRepository*/)
        {
            _DataFieldRepository = dataFieldRepository;
            _DataFieldRecordRepository = dataFieldRecordRepository;
            //_DataTypeRepository = dataTypeRepository;
        }
        public async Task<CreateOrUpdateDataFieldDto> CreateOrEdit(CreateOrUpdateDataFieldDto input)
        {
            if (input.Id == null)
            {
                return await Create(input);
            }
            else
            {
                return await Update(input);
            }
        }

        private async Task<CreateOrUpdateDataFieldDto> Create(CreateOrUpdateDataFieldDto input)
        {
            var DataFields = await _DataFieldRepository.GetAll().ToListAsync();
            var fldNameExist = DataFields.Any(a => a.Name == input.Name);

            if (fldNameExist)
            {
                throw new UserFriendlyException(L("FieldNameAlreadyExist"));
            }

            var fld = ObjectMapper.Map<DataField>(input);

            await _DataFieldRepository.InsertAsync(fld);
            input.Id = fld.Id;

            return input;
        }
        private async Task<CreateOrUpdateDataFieldDto> Update(CreateOrUpdateDataFieldDto input)
        {
            bool fldNameExist = false;
            var DataFields = await _DataFieldRepository.GetAll().ToListAsync();
            var oldItem = DataFields.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                fldNameExist = DataFields.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (fldNameExist)
            {
                throw new UserFriendlyException(L("FieldNameAlreadyExist"));
            }

            var fld = ObjectMapper.Map<DataField>(input);

            oldItem.Update(fld);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasRecords(input))
                throw new UserFriendlyException(L("FieldHasRelatedRecords"));

            await _DataFieldRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataFieldDto>> GetDataFields(GetDataFieldInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _DataFieldRepository.GetAllIncluding(x => x.CreatorUser, x => x.Category, x => x.Unit, x=>x.Source)
                .WhereIf(input.SourceId != null, a => a.SourceId == input.SourceId)
                .WhereIf(input.CategoryId != null, a => a.CategoryId == input.CategoryId)
                .WhereIf(input.TypeId != null, a => (int)a.TypeId == input.TypeId)
                .WhereIf(input.UnitId != null, a => a.UnitId == input.UnitId)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter) || a.Description.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataFieldDto>>(pagedAndFilteredResult);

                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataFieldDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<PagedResultDto<DataFieldDto>> GetDataFieldsByType(GetDataFieldInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            int type = Convert.ToInt32(input.Filter);
            var filteredResult = _DataFieldRepository.GetAllIncluding(x => x.CreatorUser, x => x.Category, x => x.Unit)
                .WhereIf(type > 0, a => (int)a.TypeId == type);
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(defaultOrder).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataFieldDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataFieldDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<PagedResultDto<DataFieldDto>> GetDataFieldsByTypeAndCategory(GetDataFieldFilter input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _DataFieldRepository.GetAllIncluding(x => x.CreatorUser, x => x.Category, x => x.Unit)
                .WhereIf(input.TypeId > 0, a => (int)a.TypeId == input.TypeId && (input.CategoryId != null ? a.CategoryId == input.CategoryId : true));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(defaultOrder).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataFieldDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataFieldDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateDataFieldDto> GetForEdit(EntityDto<Guid> input)
        {
            var Field = await _DataFieldRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Field == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateDataFieldDto>(Field);
        }

        private async Task<bool> HasRecords(EntityDto<Guid> input)
        {
            var RecordFound = await _DataFieldRecordRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (RecordFound == null)
                return false;
            else
                return true;
        }
    }
}
