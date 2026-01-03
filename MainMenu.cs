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
            // gui: mainMenu,
            // graphics: refresh rate 
            // sim: smoothingRad, dt, viscMultiplier,
            // particles: count, mass,
            // constants: restDensity, SOS

            Simulation SimulationWindow = new Simulation(
                this, 
                50,
                20, 20, 2,
                500, 100,
                2.5f, 150, 1);
            SimulationWindow.Show();
            this.Hide();
        }
    }
}
