using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataFinancialYear.Dtos;

namespace Template.CompanyData.ComDataFinancialYear
{
    public class DataFinancialYearAppService : TemplateAppServiceBase, IDataFinancialYearAppService
    {
        private readonly IRepository<DataFinancialYear, Guid> _DataFinYearRepository;
        private readonly IRepository<DataFieldRecord, Guid> _DataFieldRecordRepository;

        public DataFinancialYearAppService(IRepository<DataFinancialYear, Guid> dataFinYearRepository, IRepository<DataFieldRecord, Guid> dataFieldRecordRepository)
        {
            _DataFinYearRepository = dataFinYearRepository;
            _DataFieldRecordRepository = dataFieldRecordRepository;
        }
        public async Task<CreateOrUpdateDataFinancialYearDto> CreateOrEdit(CreateOrUpdateDataFinancialYearDto input)
        {
            if (input.Id == null || input.Id == Guid.Empty)
            {
                return await Create(input);
            }
            else
            {
                return await Update(input);
            }
        }

        private async Task<CreateOrUpdateDataFinancialYearDto> Create(CreateOrUpdateDataFinancialYearDto input)
        {
            if (input.DateFrom.Month != 7 || input.DateTo.Month != 6)
                throw new UserFriendlyException(L("FinancialYearIsNotValid"));
            var finExists = await FinancialYearExistsAsync(input);
            if (finExists)
            {
                throw new UserFriendlyException(L("FinancialYearNameAlreadyExist"));
            }

            var fin = ObjectMapper.Map<DataFinancialYear>(input);

            await _DataFinYearRepository.InsertAsync(fin);
            input.Id = fin.Id;

            return input;
        }
        private async Task<CreateOrUpdateDataFinancialYearDto> Update(CreateOrUpdateDataFinancialYearDto input)
        {
            bool finNameExist = false;
            var DataFinYears = await _DataFinYearRepository.GetAll().ToListAsync();
            var oldItem = DataFinYears.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                finNameExist = DataFinYears.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (finNameExist)
            {
                throw new UserFriendlyException(L("FinancialYearNameAlreadyExist"));
            }

            var fin = ObjectMapper.Map<DataFinancialYear>(input);

            oldItem.Update(fin);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasFields(input))
                throw new UserFriendlyException(L("FinancialYearHasRelatedFields"));

            await _DataFinYearRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataFinancialYearDto>> GetDataFinancialYears(GetDataFinancialYearInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _DataFinYearRepository.GetAll()//.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataFinancialYearDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataFinancialYearDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateDataFinancialYearDto> GetForEdit(EntityDto<Guid> input)
        {
            var finYear = await _DataFinYearRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (finYear == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateDataFinancialYearDto>(finYear);
        }

        private async Task<bool> HasFields(EntityDto<Guid> input)
        {
            var FieldRecordFound = await _DataFieldRecordRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (FieldRecordFound == null)
                return false;
            else
                return true;
        }

        private async Task<bool> FinancialYearExistsAsync(CreateOrUpdateDataFinancialYearDto obj)
        {
            var res = false;
            var DataFinancialYears = await _DataFinYearRepository.GetAll().ToListAsync();
            res = DataFinancialYears.Any(a => a.Name == obj.Name || a.DateFrom.Date == obj.DateFrom.Date || 
                                              a.DateTo.Date == obj.DateTo.Date);

            return res;
        }
    }
}