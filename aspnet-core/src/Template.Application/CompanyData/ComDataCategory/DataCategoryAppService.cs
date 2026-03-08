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

namespace Template.CompanyData.ComDataCategory
{
    public class DataCategoryAppService : TemplateAppServiceBase, IDataCategoryAppService
    {
        private readonly IRepository<DataCategory, Guid> _DataCategoryRepository;
        private readonly IRepository<DataField, Guid> _DataFieldRepository;

        public DataCategoryAppService(IRepository<DataCategory, Guid> dataCategoryRepository, IRepository<DataField, Guid> dataFieldRepository)
        {
            _DataCategoryRepository = dataCategoryRepository;
            _DataFieldRepository = dataFieldRepository;
        }
        public async Task<CreateOrUpdateDataCategoryDto> CreateOrEdit(CreateOrUpdateDataCategoryDto input)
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

        private async Task<CreateOrUpdateDataCategoryDto> Create(CreateOrUpdateDataCategoryDto input)
        {
            var DataCategories = await _DataCategoryRepository.GetAll().ToListAsync();
            var empNameExist = DataCategories.Any(a => a.Name == input.Name);

            if (empNameExist)
            {
                throw new UserFriendlyException(L("CategoryNameAlreadyExist"));
            }

            var emp = ObjectMapper.Map<DataCategory>(input);

            await _DataCategoryRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateDataCategoryDto> Update(CreateOrUpdateDataCategoryDto input)
        {
            bool catNameExist = false;
            var DataCategories = await _DataCategoryRepository.GetAll().ToListAsync();
            var oldItem = DataCategories.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                catNameExist = DataCategories.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (catNameExist)
            {
                throw new UserFriendlyException(L("CategoryNameAlreadyExist"));
            }

            var cat = ObjectMapper.Map<DataCategory>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasFields(input))
                throw new UserFriendlyException(L("CategoryHasRelatedFields"));

            await _DataCategoryRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataCategoryDto>> GetDataCategories(GetDataCategoryInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _DataCategoryRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataCategoryDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataCategoryDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateDataCategoryDto> GetForEdit(EntityDto<Guid> input)
        {
            var Category = await _DataCategoryRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Category == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateDataCategoryDto>(Category);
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

        public async Task<string> GetNameById(Guid id)
        {
            string name = _DataCategoryRepository.GetAsync(id).Result.Name;
            return name;
        }
    }
}
