
using System;
using System.Collections.Generic;
using System.Threading;

namespace Recall_Analysis
{
    public enum Rating : sbyte { Again = 1, Hard = 2, Good = 3, Easy = 4 }

    public enum State : sbyte { New = 0, Learning = 1, Review = 2, Relearning = 3 }

    public class Card
    {
        //add DB specific properties if needed
        
        //sample primary key for testing only
        public int Id { get; private set; }
        private static int nextId;
        
        //FSRS PROPERTIES
        public DateTime Due { get; set; }
        public double Stability { get; set; }
        public double Difficulty { get; set; }
        public ulong ElapsedDays { get; set; }
        public ulong ScheduledDays { get; set; }
        public ulong Reps { get; set; }
        public ulong Lapses { get; set; }
        public State State { get; set; }
        public DateTime LastReview { get; set; }

        public Card()
        {
            Due = DateTime.MinValue;
            Stability = 0;
            Difficulty = 0;
            ElapsedDays = 0;
            ScheduledDays = 0;
            Reps = 0;
            Lapses = 0;
            State = State.New;
            LastReview = DateTime.MinValue;
            
            //auto increment for test id
            Id = Interlocked.Increment(ref nextId);
        }

        public Card Clone()
        {
            return (Card)MemberwiseClone();
        }
    }

    public class ReviewLog
    {
        public Rating Rating { get; set; }
        public ulong ScheduledDays { get; set; }
        public ulong ElapsedDays { get; set; }
        public DateTime Review { get; set; }
        public State State { get; set; }
    }

    public class SchedulingInfo
    {
        public Card Card { get; set; }
        public ReviewLog ReviewLog { get; set; }
    }

    public class RecordLog : Dictionary<Rating, SchedulingInfo>
    {
        public RecordLog() : base() { }
    }

    public class ReviewHistory
    {
        public int CardId { get; private set; }
        public ICollection<ReviewLog> ReviewLogs { get; private set; } = new List<ReviewLog>();

        public ReviewHistory(int cardId)
        {
            CardId = cardId;
        }
    }
}
