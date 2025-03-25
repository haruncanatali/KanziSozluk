using KanziSozluk.Domain.Base;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Domain.Entities
{
    public class TopicCategory : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public TopicCategoryStatus Status { get; set; }

        public List<Topic> Topics { get; set; }
    }
}
