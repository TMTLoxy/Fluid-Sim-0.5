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
            int graphicsFrameInterval = 50;
            float graphicsSmoothingRad = 40;

            float smoothingRadius = 15;
            int simulationFrameInterval = 15;
            float viscosityMultiplier = 0.25f;

            float restDensity = 3;
            float idealParticleDistance = 1.5f;
            float speedOfSound = 20;
            float gravity = 10f;

            int particleCount = 2000;
            float particleMass = restDensity * idealParticleDistance * idealParticleDistance;



            Simulation SimulationWindow = new Simulation(
                this, 
                graphicsFrameInterval, graphicsSmoothingRad,
                smoothingRadius, simulationFrameInterval, viscosityMultiplier,
                particleCount, particleMass,
                speedOfSound, restDensity, gravity);
            SimulationWindow.Show();
            this.Hide();
        }

        #region GUI
        #region Preview Panel
        //private void pnl_SimulationPreview_Paint(object sender, PaintEventArgs e)
        //{

        //}
        #endregion
        #endregion
    }
}
