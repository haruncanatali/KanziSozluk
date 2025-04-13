using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Application.Entries.Queries.Dtos
{
    public class EntryDto : BaseDto, IMapFrom<Entry>
    {
        public string Content { get; set; }
        public long UserId { get; set; }
        public long TopicId { get; set; }
        public EntryStatus Status { get; set; }

        public string CreatedAtTxt { get; set; }
        public string CreatedByUsername { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public string StatusTxt { get; set; }
        public string TopicTitle { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Entry, EntryDto>()
                .ForMember(dest => dest.CreatedAtTxt, opt =>
                    opt.MapFrom(c => c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.CreatedByUsername, opt =>
                    opt.MapFrom(c => c.User.UserName.SafeTrim()))
                .ForMember(dest => dest.LikeCount, opt =>
                    opt.MapFrom(c => c.EntryLikes.Count(x => x.IsUpvote)))
                .ForMember(dest => dest.DislikeCount, opt =>
                    opt.MapFrom(c => c.EntryLikes.Count(x => x.IsUpvote == false)))
                .ForMember(dest => dest.StatusTxt, opt => 
                    opt.MapFrom(c=>c.Status.GetDescription()))
                .ForMember(dest => dest.TopicTitle, opt => 
                    opt.MapFrom(c=>c.Topic.Title));
        }
    }
}
