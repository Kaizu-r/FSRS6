using System.Collections.Generic;
using System.IO;


namespace Recall_Analysis;


//for testing only, remove once DB is implemented
/*
 * for DB, implement this type of relationship
 *  1 Card -> 1 ReviewHistory -> Many ReviewLog
 */
public class DbTest
{
    public List<Card> Cards { get; set; } = new List<Card>();
    public string Path { get; set; }= "TestDb.txt";

    public void Save()
    {
        
        
        File.WriteAllText(Path, "");    //reset file
        for (int i = 0; i < Cards.Count; i++)
        {
            string id = Cards[i].Id.ToString();
            string state = Cards[i].State.ToString();
            string difficulty = Cards[i].Difficulty.ToString("F4");
            string stability = Cards[i].Stability.ToString("F4");
            string lastReview = Cards[i].LastReview.ToString();
            string elapsedDays = Cards[i].ElapsedDays.ToString();
            string scheduledDays = Cards[i].ScheduledDays.ToString();
            string reps = Cards[i].Reps.ToString();
            string lapses = Cards[i].Lapses.ToString();
            string due = Cards[i].Due.ToString();
            string line = $"{id},{state},{difficulty},{stability},{lastReview},{elapsedDays},{scheduledDays},{reps},{lapses},{due}\n";
            File.AppendAllText(Path, line);
        }

    }
    public List<Card> GetAllCards()
    {
        return Cards;
    }

    public void Load()
    {
        if (File.Exists(Path))
        {
            StreamReader sr = new StreamReader(Path);
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split(',');
                if (parts.Length == 10)
                {
                    //parse properties
                    int id = int.Parse(parts[0]);
                    State state = (State)System.Enum.Parse(typeof(State), parts[1]);
                    double difficulty = double.Parse(parts[2]);
                    double stability = double.Parse(parts[3]);
                    DateTime lastReview = DateTime.Parse(parts[4]);
                    ulong elapsedDays = ulong.Parse(parts[5]);
                    ulong scheduledDays = ulong.Parse(parts[6]);
                    ulong reps = ulong.Parse(parts[7]);
                    ulong lapses = ulong.Parse(parts[8]);
                    DateTime due = DateTime.Parse(parts[9]);
                    
                    //create card and add to list
                    Card card = new Card
                    {
                        State = state,
                        Difficulty = difficulty,
                        Stability = stability,
                        LastReview = lastReview,
                        ElapsedDays = elapsedDays,
                        ScheduledDays = scheduledDays,
                        Reps = reps,
                        Lapses = lapses,
                        Due = due
                    };
                    
                    Cards.Add(card);
                }
            }
        }
        
        Console.WriteLine("File Not Found");
    }
    
    public void AddCard(Card card)
    {
        Cards.Add(card);
        Save();
    }

    public void RemoveCard(Card card)
    {
        Cards.Remove(card);
        Save();
    }
    
    public void UpdateCard(Card card)
    {
        
        Cards.Remove(card);
        Cards.Add(card);
        Save();
    }
}