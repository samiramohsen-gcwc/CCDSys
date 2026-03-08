using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataQuarter.Dto;
using Template.CompanyData.ComDataType.Dto;

namespace Template.CompanyData.ComDataQuarter.Mapper
{
    public class DataQuarterMapperProfile : Profile
    {
        public DataQuarterMapperProfile()
        {
            CreateMap<Quarter, DataQuarterDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => (int)input))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.ToFriendlyString())).ReverseMap();

            //CreateMap<DataType, CreateOrUpdateDataTypeDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
            //    .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}
