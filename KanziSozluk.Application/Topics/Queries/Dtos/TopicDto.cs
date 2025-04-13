using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Application.Topics.Queries.Dtos
{
    public class TopicDto : BaseDto, IMapFrom<Topic>
    {
        public string Title { get; set; }
        public TopicStatus Status { get; set; }
        public long TopicCategoryId { get; set; }

        public string StatusTxt { get; set; }
        public string CreatedAtTxt { get; set; }
        public string UpdatedTxt { get; set; }

        public string TopicCategoryTitle { get; set; }
        public int EntryCount { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Topic, TopicDto>()
                .ForMember(dest => dest.StatusTxt, opt =>
                    opt.MapFrom(c => c.Status.GetDescription()))
                .ForMember(dest => dest.CreatedAtTxt, opt =>
                    opt.MapFrom(c => c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.UpdatedTxt, opt =>
                    opt.MapFrom(c => c.UpdatedAt.ToPrivateNullableDateString(true)))
                .ForMember(dest => dest.TopicCategoryTitle, opt => 
                    opt.MapFrom(c=>c.TopicCategory.Name));
        }
    }
}
