using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fluid_Sim_0._5
{
    public partial class Simulation : Form
    {
        // Parameters
        #region GUI
        MainMenu mainMenu;
        #endregion
        #region Graphics
        private float[,] densityField;
        private Bitmap displayBitmap;
        #endregion
        #region Simulation
        #region Particles
        private int particleCount;
        private Particle[] particles;
        private Vector2[] newParticleVels;
        #endregion
        #region Simulation Settings
        private float smoothingRadius;
        #endregion
        #region Grid & Walls
        #endregion
        #endregion
        public Simulation(MainMenu mainMenu)
        {
            this.mainMenu = mainMenu;
            InitializeComponent();
        }


        #region Simulation Loop
        private void SimulationClock_Tick(object sender, EventArgs e)
        {
            // save the previous postition, use pos as the predicted position
            // do all the calculations the get the actual next position which is then saved in pos
            // it's velocity which is then used to predict next position is just the vector from previous pos to pos

            // use the newParticleVels array to store all of the changes to the particles' particles velocities then loop over the array and apply at the end 

            // predict particle positions
            Parallel.For(0, particleCount, i =>
            {

            });

            // calculate densities and pressure
            Parallel.For(0, particleCount, i =>
            {

            });

            // calculate & apply forces/ velocities
            Parallel.For(0, particleCount, i =>
            {

            });
        }
        #endregion

        #region Graphics
        private void GraphicsClock_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < densityField.GetLength(0); i++)
            {
                for (int j = 0; j < densityField.GetLength(1); j++)
                {
                    // get density at that point
                }
            }

            // create bitmap using density field
        }
        #endregion

        #region GUI
        private void PauseSim_btn_Click(object sender, EventArgs e)
        {
            if (SimulationClock.Enabled) SimulationClock.Enabled = false;
            else SimulationClock.Enabled = true;
        }

        private void EndSim_btn_Click(object sender, EventArgs e)
        {
            mainMenu.Show();
            this.Close();
        }

        #endregion

        private void PauseSim_btn_Click_1(object sender, EventArgs e)
        {

        }
    }
}
