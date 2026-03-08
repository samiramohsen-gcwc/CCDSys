using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using Template.CompanyData.ComDataCategory.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataUnit;
using Template.CompanyData.ComDataUnit.Dto;

namespace Template.CompanyData.ComDataCategory
{
    public class DataUnitAppService : TemplateAppServiceBase, IDataUnitAppService
    {
        private readonly IRepository<DataUnit, Guid> _DataUnitRepository;
        private readonly IRepository<DataField, Guid> _DataFieldRepository;

        public DataUnitAppService(IRepository<DataUnit, Guid> dataUnitRepository, IRepository<DataField, Guid> dataFieldRepository)
        {
            _DataUnitRepository = dataUnitRepository;
            _DataFieldRepository = dataFieldRepository;
        }
        public async Task<CreateOrUpdateDataUnitDto> CreateOrEdit(CreateOrUpdateDataUnitDto input)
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

        private async Task<CreateOrUpdateDataUnitDto> Create(CreateOrUpdateDataUnitDto input)
        {
            var DataUnits = await _DataUnitRepository.GetAll().ToListAsync();
            var empNameExist = DataUnits.Any(a => a.Name == input.Name);

            if (empNameExist)
            {
                throw new UserFriendlyException(L("UnitNameAlreadyExist"));
            }

            var unt = ObjectMapper.Map<DataUnit>(input);

            await _DataUnitRepository.InsertAsync(unt);
            input.Id = unt.Id;

            return input;
        }
        private async Task<CreateOrUpdateDataUnitDto> Update(CreateOrUpdateDataUnitDto input)
        {
            bool untNameExist = false;
            var DataUnits = await _DataUnitRepository.GetAll().ToListAsync();
            var oldItem = DataUnits.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                untNameExist = DataUnits.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (untNameExist)
            {
                throw new UserFriendlyException(L("UnitNameAlreadyExist"));
            }

            var unt = ObjectMapper.Map<DataUnit>(input);

            oldItem.Update(unt);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasFields(input))
                throw new UserFriendlyException(L("UnitHasRelatedFields"));

            await _DataUnitRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataUnitDto>> GetDataUnits(GetDataUnitInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _DataUnitRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataUnitDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataUnitDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateDataUnitDto> GetForEdit(EntityDto<Guid> input)
        {
            var unit = await _DataUnitRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (unit == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateDataUnitDto>(unit);
        }

        private async Task<bool> HasFields(EntityDto<Guid> input)
        {
            var FieldFound = await _DataFieldRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (FieldFound == null)
                return false;
            else
                return true;
        }
    }
}
