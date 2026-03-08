using App.Application.Services.Dto;
using App.Domain.Repositories;
using App.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataQuarter.Dto;
using Template.CompanyData.ComDataType;
using Template.CompanyData.ComDataType.Dto;

namespace Template.CompanyData.ComDataQuarter
{
    public class DataQuarterAppService : TemplateAppServiceBase, IDataQuarterAppService
    {
        public DataQuarterAppService()
        {
        }

        public async Task<PagedResultDto<DataQuarterDto>> GetDataQuarters(GetDataQuarterInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = Enum.GetValues(typeof(Quarter)).Cast<Quarter>().ToList();

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                //var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataQuarterDto>>(filteredResult);
                var totalCount = filteredResult.Count;
                return new PagedResultDto<DataQuarterDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }
    }
}
