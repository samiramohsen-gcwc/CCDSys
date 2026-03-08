using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataSource.Dto;

namespace Template.CompanyData.ComDataSource.Mapper
{
    public class DataSourceMapperProfile : Profile
    {
        public DataSourceMapperProfile()
        {
            CreateMap<DataSource, DataSourceDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<DataSource, CreateOrUpdateDataSourceDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<DataSource, DataSourceListDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}