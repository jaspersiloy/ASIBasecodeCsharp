using AutoMapper;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.Extensions.DependencyInjection;

namespace ASI.Basecode.WebApp
{
    // AutoMapper configuration
    internal partial class StartupConfigurer
    {
        /// <summary>
        /// Configure auto mapper
        /// </summary>
        private void ConfigureAutoMapper()
        {
            var mapperConfiguration = new MapperConfiguration(config =>
            {
                config.AddProfile(new AutoMapperProfileConfiguration());
            });

            this._services.AddSingleton<IMapper>(sp => mapperConfiguration.CreateMapper());
        }

        private class AutoMapperProfileConfiguration : Profile
        {
            public AutoMapperProfileConfiguration()
            {
                CreateMap<UserViewModel, User>();

                // Map from ViewModel to Entity - ignore audit fields to preserve existing values
                CreateMap<ProductViewModel, Product>()
                    .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedTime, opt => opt.Ignore());

                // Map from Entity to ViewModel
                CreateMap<Product, ProductViewModel>();

                // Map from ViewModel to Entity - map BookTitle to Title and ignore audit fields
                CreateMap<BookViewModel, Book>()
                    .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.BookTitle))
                    .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedTime, opt => opt.Ignore());

                // Map from Entity to ViewModel
                CreateMap<Book, BookViewModel>()
                    .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Title));
            }
        }
    }
}
