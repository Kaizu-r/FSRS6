
using System;
using System.Collections.Generic;
using System.Linq;

namespace Recall_Analysis
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var parameters = Parameters.DefaultParam();
            var fsrs = FSRS.NewFSRS(parameters);
            var rnd = new Random();
            var now = DateTime.UtcNow;
            
            int cardCount = 5;
            var cards = new List<Card>(cardCount);
            var remaining = new Dictionary<int, int>(cardCount);

            for (int i = 0; i < cardCount; i++)
            {
                var card = new Card
                {
                    Difficulty = 1.0 + rnd.NextDouble() * 9.0,
                    Stability = 0.5 + rnd.NextDouble() * 19.5,
                    Reps = (ulong)rnd.Next(0, 10),
                    Lapses = (ulong)rnd.Next(0, 3),
                    State = (rnd.NextDouble() < 0.5) ? State.New : State.Review
                };

                //set random last review for old cards
                if (card.State != State.New)
                {
                    card.LastReview = now.AddDays(-rnd.Next(1, 90));
                }

                cards.Add(card);
                remaining[i] = rnd.Next(1, 4); 
                Console.WriteLine($"Card {i + 1} initial: State={card.State}, Difficulty={card.Difficulty:F3}, Stability={card.Stability:F3}, LastReview={card.LastReview}, TargetReviews={remaining[i]}");
            }

            Console.WriteLine();
            int step = 0;

            // Continue until all remaining counts reach zero
            while (remaining.Values.Any(v => v > 0))
            {
                step++;

                // pick index of card with earliest effective due (treat MinValue as now)
                int nextIndex = -1;
                DateTime earliest = DateTime.MaxValue;
                for (int i = 0; i < cards.Count; i++)
                {
                    if (remaining[i] <= 0) continue;
                    var due = cards[i].Due == DateTime.MinValue ? now : cards[i].Due;
                    if (due < earliest)
                    {
                        earliest = due;
                        nextIndex = i;
                    }
                }

                if (nextIndex == -1) break; // defensive

                // advance time to the card's due if needed
                if (now < earliest) now = earliest;

                var card = cards[nextIndex];

                // compute retrievability before applying the review
                double retrievability = fsrs.GetRetrievability(card, now);

                // pick a random grade and perform the review
                var grades = new[] { Rating.Again, Rating.Hard, Rating.Good, Rating.Easy };
                var grade = grades[rnd.Next(grades.Length)];

                var result = fsrs.Next(card, now, grade);

                // print result
                Console.WriteLine($"Step {step,2} - Card {nextIndex + 1}: Grade={grade}, Interval(days)={result.Card.ScheduledDays}, Difficulty={result.Card.Difficulty:F3}, Retrievability(pre)={retrievability:F3}, Stability={result.Card.Stability:F3}, RemainingBefore={remaining[nextIndex]}");

                // update card and remaining count
                cards[nextIndex] = result.Card;
                remaining[nextIndex] = Math.Max(0, remaining[nextIndex] - 1);

                // advance time slightly to emulate session progression
                now = now.AddMinutes(1);
            }

            Console.WriteLine();
            Console.WriteLine("Session complete. Final card states:");
            for (int i = 0; i < cards.Count; i++)
            {
                var c = cards[i];
                Console.WriteLine($"Card {i + 1}: State={c.State}, Due={c.Due}, ScheduledDays={c.ScheduledDays}, Difficulty={c.Difficulty:F3}, Stability={c.Stability:F3}, Reps={c.Reps}, Lapses={c.Lapses}");
            }
        }
    }
}

