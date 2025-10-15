using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProjects
{
    public partial class Main : Form
    {


        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            cboSport.SelectedIndex = 1;
        }

        private void cboSport_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideNullColumns();
        }

        private void HideNullColumns()
        {

        }

        private void dgvGames_SelectionChanged(object sender, EventArgs e)
        {

        }

      
    }
}
