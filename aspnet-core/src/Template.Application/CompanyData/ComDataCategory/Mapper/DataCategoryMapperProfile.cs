using AutoMapper;
using Template.CompanyData.ComDataCategory.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataCategory.Mapper
{
    public class DataCategoryMapperProfile : Profile
    {
        public DataCategoryMapperProfile()
        {
            CreateMap<DataCategory, DataCategoryDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<DataCategory, CreateOrUpdateDataCategoryDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<DataCategory, DataCategoryListDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}
