using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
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
        private List<Particle> particles;
        private Vector2[] newParticleVels;

        private int[] cellKeys;
        private int[] startIndexes;
        #endregion
        #region Simulation Settings
        private float smoothingRadius;
        private float dt; // time interval between frames
        #endregion
        #region Cells & Walls
        private float cellWidth;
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
            // use the newParticleVels array to store all of the changes to the particles' particles velocities then loop over the array and apply at the end 

            // save previous position then update pos using velocity (predicted position)
            Parallel.For(0, particles.Count, i =>
            {
                particles[i].predictPosition(dt);
            });

            clearCellInfo();
            updateCellInfo();

            // find neighbours, density, pressure
            Parallel.For(0, particles.Count, i =>
            {

            });

            // pressure force, viscosity
            Parallel.For(0, particles.Count, i =>
            {

            });

            // apply/calculate velocities
            Parallel.For(0, particles.Count, i =>
            {

            });
        }
        public void updateCellInfo()
        {
            Parallel.For(0, particles.Count, i =>
            {
                int hashKey = createHashKey(particles[i].getCell(cellWidth));
                cellKeys[i] = hashKey;
            });
            sortKeys(cellKeys, 0, cellKeys.Length);
        }

        public int createHashKey(Vector2 cell)
        {
            int hash = (int)(cell.X * 8243 + cell.Y * 9049);
            return hash % particles.Count;
        }

        #region sort
        public int[] sortKeys(int[] keys)
        {
            if (keys.Length >=2)
        }

        #endregion

        public void clearCellInfo()
        {
            cellKeys = new int[particles.Count];
            startIndexes = new int[particles.Count];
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
    }
}
