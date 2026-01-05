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
            float graphicsSmoothingRad = 30;

            float smoothingRadius = 15;
            int simulationFrameInterval = 15;
            float viscosityMultiplier = 0.5f;

            float restDensity = 6;
            float idealParticleDistance = 2.5f;
            float speedOfSound = 30;
            float gravity = 4f;

            int particleCount = 1000;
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
    }
}
