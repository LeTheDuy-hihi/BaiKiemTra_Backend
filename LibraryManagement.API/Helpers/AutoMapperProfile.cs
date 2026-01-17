using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.API.Models;

namespace LibraryManagement.API.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryCreateDto, Category>();
            
            // Book mappings
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.CategoryName, 
                          opt => opt.MapFrom(src => src.Category.Name));
            
            CreateMap<BookCreateDto, Book>();
        }
    }
}

