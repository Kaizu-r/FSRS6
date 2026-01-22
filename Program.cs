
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

            var db = new DbTest();
            
            int cardCount = 5;
            var cards = new List<Card>(cardCount);

            var grades = new[] { Rating.Again, Rating.Hard, Rating.Good, Rating.Easy };
            
           
            for(int i = 0; i < cardCount; i++)
            {
                var card = new Card()
                {
                    Difficulty = parameters.InitDifficulty(Rating.Easy),
                    Stability = parameters.InitStability(Rating.Easy),
                    State = State.New,
                    Due = now
                };
                cards.Add(card);

            }
            
            //simulate reviews
            int reviewsPerCard = 10;
            int[] reviews = new int[cardCount];
            for (int i = 0; i < cardCount; i++)
            {
                reviews[i] = reviewsPerCard;
            }

            while (reviews.Max() > 0)
            {
                //find next card to review
                DateTime nextDue = DateTime.MaxValue;
                int nextCardIndex = -1;
                for (int i = 0; i < cardCount; i++)
                {
                    if (reviews[i] == 0) continue;
                    if (cards[i].Due < nextDue)
                    {
                        nextDue = cards[i].Due;
                        nextCardIndex = i;
                    }
                }
                
                if (nextCardIndex == -1) break; //no more cards to review
                
                var card = cards[nextCardIndex];
                now = card.Due;
                var rating = grades[rnd.Next(grades.Length)];
                if(reviews[nextCardIndex] > reviewsPerCard - 2)
                {
                    rating = grades[0];
                }
                
                var result = fsrs.Next(card, now, rating);
                cards[nextCardIndex] = result.Card;
                reviews[nextCardIndex]--;
                
            }
            

            foreach (var card in cards)
            {
                Console.WriteLine(
                    $"Card ID: {card.Id}, State: {card.State}, Due: {card.Due}, Stability: {card.Stability:F2}, Difficulty: {card.Difficulty:F2}, Interval: {card.ScheduledDays} days");
                
                db.AddCard(card);
            }
            
            /*
            db.Load();
            cards = db.GetAllCards();
            
            foreach (var card in cards)
            {
                Console.WriteLine(
                    $"Card ID: {card.Id}, State: {card.State}, Due: {card.Due}, Stability: {card.Stability:F2}, Difficulty: {card.Difficulty:F2}, Interval: {card.ScheduledDays} days");
            }
            */
        }
    }
}

