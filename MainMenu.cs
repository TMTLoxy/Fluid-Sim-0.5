using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fluid_Sim_0._5
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void StartSim_btn_Click(object sender, EventArgs e)
        {
            Simulation SimulationWindow = new Simulation(this);
            SimulationWindow.Show();
            this.Hide();
        }
    }
}
