using System;

namespace _1С_Спутник
{
    [Serializable]
    public class ReviewItem
    {
        public int AuthorUserId { get; set; }
        public string AuthorName { get; set; }
        public string Company { get; set; }
        public int Rating { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}