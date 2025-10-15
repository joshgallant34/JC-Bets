using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace FinalProjects
{
    
    static class StaticHelper
    {
        public static List<Game> LoadFile()
        {
            List<Game> Games = new List<Game>();

            OpenFileDialog ofdGetFile = new OpenFileDialog();

            if (ofdGetFile.ShowDialog() == DialogResult.OK)
            {
                string UsedPath = ofdGetFile.FileName;
                try
                {
                    using (StreamReader sr = new StreamReader(UsedPath))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            string[] parts = line.Split(',');

                            if (parts.Length >= 5)
                            {
                                string sportType = parts[0].Trim();
                                string team1 = parts[1].Trim();
                                string team2 = parts[2].Trim();
                                double oddsTeam1 = Convert.ToDouble(parts[3]);
                                double oddsTeam2 = Convert.ToDouble(parts[4]);

                                if (sportType.ToLower() == "basketball" && parts.Length == 6)
                                {
                                    double overUnderPoints = Convert.ToDouble(parts[5]);
                                    Games.Add(new BasketballGame(team1, team2, oddsTeam1, oddsTeam2, overUnderPoints));
                                }
                                else if (sportType.ToLower() == "football" && parts.Length == 6)
                                {
                                    string firstTouchdownScorer = parts[5].Trim();
                                    Games.Add(new FootballGame(team1, team2, oddsTeam1, oddsTeam2, firstTouchdownScorer));
                                }
                                else if (sportType.ToLower() == "hockey" && parts.Length == 7)
                                {
                                    double puckLine = Convert.ToDouble(parts[5]);
                                    double fightOdds = Convert.ToDouble(parts[6]);
                                    Games.Add(new HockeyGame(team1, team2, oddsTeam1, oddsTeam2, puckLine, fightOdds));
                                }
                                else if (sportType.ToLower() == "soccer" && parts.Length == 6)
                                {
                                    double redCardOdds = Convert.ToDouble(parts[5]);
                                    Games.Add(new SoccerGame(team1, team2, oddsTeam1, oddsTeam2, redCardOdds));
                                }
                                else if (sportType.ToLower() == "mma" && parts.Length == 6)
                                {
                                    string methodOfVictory = parts[5].Trim();
                                    Games.Add(new MMAGame(team1, team2, oddsTeam1, oddsTeam2, methodOfVictory));
                                }
                                else
                                {
                                    Console.WriteLine($"Unknown sport type: {sportType}");
                                }
                            }
                        }
                    }

                    return Games;
                }
                catch
                {
                    MessageBox.Show("Load Failed");
                    return Games; // Return what we have, even if it's empty
                }
            }

            // 👇 Return empty list if dialog was canceled
            return Games;
        }
    }
}
