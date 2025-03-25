using KanziSozluk.Domain.Base;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;

namespace KanziSozluk.Domain.Entities
{
    public class Entry : BaseEntity
    {
        public string Content { get; set; }

        public EntryStatus Status { get; set; }

        public long UserId { get; set; }
        public long TopicId { get; set; }

        public User User { get; set; }
        public Topic Topic { get; set; }
        public List<EntryLike> EntryLikes { get; set; }
    }
}
