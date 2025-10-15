using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProjects
{
    public class User
    {
        public int UserID { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Access { get; set; } // "Admin" or "Customer"

        public User(int userID, string password, string name, string access)
        {
            UserID = userID;
            Password = password;
            Name = name;
            Access = access;
        }

        public override string ToString()
        {
            return $"{Name} ({Access})";
        }
    }




    // here is gane class 

    public class Game
    {
        public string Category { get; set; }
        public string Team1 { get; set; }
        public string Team2 { get; set; }
        public double OddsTeam1 { get; set; }
        public double OddsTeam2 { get; set; }

        public Game(string category,string team1, string team2, double oddsTeam1, double oddsTeam2)
        {
            Category = category;
            Team1 = team1;
            Team2 = team2;
            OddsTeam1 = oddsTeam1;
            OddsTeam2 = oddsTeam2;
        }
    }







    // Derived class: Customer
    public class Customer : User
    {
        public List<Game> BetSlip { get; set; }

        public Customer(int userID, string password, string name)
            : base(userID, password, name, "Customer")
        {
            BetSlip = new List<Game>();
        }
    }



    public partial class Admin : User
    {
        public Admin(int userid, string password, string name)
            : base(userid, password, name, "Admin")
        {

        }
    }
    public class BasketballGame : Game
    {
        public double OverUnderPoints { get; set; }

        public BasketballGame(string team1, string team2, double oddsTeam1, double oddsTeam2, double overUnderPoints)
            : base("Basketball", team1, team2, oddsTeam1, oddsTeam2) // Set category to "Basketball"
        {
            OverUnderPoints = overUnderPoints;
        }
    }

    public class FootballGame : Game
    {
        public string FirstTouchdownScorer { get; set; }

        public FootballGame(string team1, string team2, double oddsTeam1, double oddsTeam2, string firstTouchdownScorer)
            : base("Football", team1, team2, oddsTeam1, oddsTeam2) // Set category to "Football"
        {
            FirstTouchdownScorer = firstTouchdownScorer;
        }
    }

    public class HockeyGame : Game
    {
        public double PuckLine { get; set; }
        public double FightOdds { get; set; }

        public HockeyGame(string team1, string team2, double oddsTeam1, double oddsTeam2, double puckLine, double fightOdds)
            : base("Hockey", team1, team2, oddsTeam1, oddsTeam2) // Set category to "Hockey"
        {
            PuckLine = puckLine;
            FightOdds = fightOdds;
        }
    }

    public class SoccerGame : Game
    {
        public double RedCardOdds { get; set; }

        public SoccerGame(string team1, string team2, double oddsTeam1, double oddsTeam2, double redCardOdds)
            : base("Soccer", team1, team2, oddsTeam1, oddsTeam2) // Set category to "Soccer"
        {
            RedCardOdds = redCardOdds;
        }
    }

    public class MMAGame : Game
    {
        public string MethodOfVictory { get; set; }

        public MMAGame(string fighter1, string fighter2, double oddsFighter1, double oddsFighter2, string methodOfVictory)
            : base("MMA", fighter1, fighter2, oddsFighter1, oddsFighter2) // Set category to "MMA"
        {
            MethodOfVictory = methodOfVictory;
        }
    }





}
