using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NETFLIX
{
    public partial class PlayMovies : Form
    {
        public PlayMovies()
        {
            InitializeComponent();
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }
        public void PlayMovie(string filePath)
        {
            // Set the URL of the media player control to the movie file path
            axWindowsMediaPlayer1.URL = filePath;


        }

        private void ReturnButton_Click(object sender, EventArgs e)
        {
            Home home=new Home();
            home.Show();
            this.Close();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
