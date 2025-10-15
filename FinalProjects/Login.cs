using MySql.Data.MySqlClient;
using System.Configuration;


namespace FinalProjects
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        // we send these to new form
        List<Game> Data = new List<Game>();

        // connection
        MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["JCbetsDB"].ConnectionString);


        private void btnLogin_Click(object sender, EventArgs e)
        {
                     Data =   StaticHelper.LoadFile();
            SaveGamesToDatabase();
            this.Hide();

            // Create an instance of the MainForm
            Main mainForm = new Main();

            // Show the MainForm
            mainForm.Show();

        }





        private void Login_Load(object sender, EventArgs e)
        {
            
        }
        public void SaveGamesToDatabase()
        {
            using (MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["JCbetsDB"].ConnectionString))
            {
                try
                {
                    conn.Open();

                    // clear existing record 
                    string query2 = "DELETE FROM Games;";
                    // Execute the query
                    using (MySqlCommand cmd = new MySqlCommand(query2, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }











                    for (int i = 0; i < Data.Count; i++)
                    {
                        var game = Data[i];

                        // Escape single quotes in Team1 and Team2 to prevent SQL errors
                        string team1 = game.Team1.Replace("'", "''");
                        string team2 = game.Team2.Replace("'", "''");

                        // Start building the query
                        string query = "INSERT INTO Games (Category, Teamhome, Teamaway, Oddshome, Oddsaway, OverUnderPoints, FirstTouchdownScorer, FightOdds, RedCardOdds, MethodOfVictory) " +
                                       "VALUES ('" + game.Category + "', '" + team1 + "', '" + team2 + "', " + game.OddsTeam1 + ", " + game.OddsTeam2 + ", ";

                        // Handle the game-specific values
                        if (game is BasketballGame basketballGame)
                        {
                            query += (basketballGame.OverUnderPoints != null ? basketballGame.OverUnderPoints.ToString() : "NULL") + ", NULL, NULL, NULL, NULL)";
                        }
                        else if (game is FootballGame footballGame)
                        {
                            query += "NULL, '" + footballGame.FirstTouchdownScorer.Replace("'", "''") + "', NULL, NULL, NULL)";
                        }
                        else if (game is HockeyGame hockeyGame)
                        {
                            query += "NULL, NULL, " + hockeyGame.FightOdds + ", NULL, NULL)";
                        }
                        else if (game is SoccerGame soccerGame)
                        {
                            query += "NULL, NULL, NULL, " + soccerGame.RedCardOdds + ", NULL)";
                        }
                        else if (game is MMAGame mmaGame)
                        {
                            query += "NULL, NULL, NULL, NULL, '" + mmaGame.MethodOfVictory.Replace("'", "''") + "')";
                        }
                        else
                        {
                            // Fallback in case of unexpected game type
                            query += "NULL, NULL, NULL, NULL, NULL)";
                        }
         



                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                       
                    }

                    MessageBox.Show("Games have been saved to the database successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving games: " + ex.Message);
                }
            }
        }

















    }
}

