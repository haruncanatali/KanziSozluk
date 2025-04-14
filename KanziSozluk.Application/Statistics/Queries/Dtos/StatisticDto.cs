namespace KanziSozluk.Application.Statistics.Queries.Dtos
{
    public class StatisticDto
    {
        public int EntryCount { get; set; }
        public int TopicCount { get; set; }
        public int UserCount { get; set; }
        public int NumberOfVisitors { get; set; }
        public int NumberOfComplaints { get; set; }
        public int NumberOfComplaintsResolved { get; set; }

        public List<TopicEntryChartSingleData> TopicEntryChartData { get; set; }
        public List<UserStatusEntryChartSingleData> UserStatusEntryChartData { get; set; }
        public List<ComplaintMonthSingleData> ComplaintMonthData { get; set; }
    }

    public class TopicEntryChartSingleData
    {
        public int NumberOfOpenedTopics { get; set; }
        public int NumberOfOpenedEntry { get; set; }
        public string Month { get; set; }
    }

    public class UserStatusEntryChartSingleData
    {
        public int NumberOfActiveUsers { get; set; }
        public int NumberOfPassiveUsers { get; set; }
        public int EntryCount { get; set; }
        public string Month { get; set; }
    }

    public class ComplaintMonthSingleData
    {
        public int ComplaintCount { get; set; }
        public string Month { get; set; }
    }
}
