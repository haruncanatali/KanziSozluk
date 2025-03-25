using KanziSozluk.Domain.Base;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Domain.Entities
{
    public class Topic : BaseEntity
    {
        public string Title  { get; set; }
        public TopicStatus Status { get; set; }

        public long TopicCategoryId { get; set; }

        public TopicCategory TopicCategory { get; set; }
        public List<Entry> Entries { get; set; }
    }
}
