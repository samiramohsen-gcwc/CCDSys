using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataUnit.Dto;

namespace Template.CompanyData.ComDataUnit.Mapper
{
    public class DataUnitMapperProfile : Profile
    {
        public DataUnitMapperProfile()
        {
            CreateMap<DataUnit, DataUnitDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<DataUnit, CreateOrUpdateDataUnitDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<DataUnit, DataUnitListDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}