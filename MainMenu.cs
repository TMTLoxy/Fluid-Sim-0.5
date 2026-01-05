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
            // constants: SOS, restDensity, gravity
            int graphicsFrameInterval = 50;
            float graphicsSmoothingRad = 30;

            float smoothingRadius = 5;
            int simulationFrameInterval = 20;
            float viscosityMultiplier = 2;

            float restDensity = 15;
            float idealParticleDistance = 5;
            float speedOfSound = 100;
            float gravity = 2;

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
    }
}
