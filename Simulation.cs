using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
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
        int simulationFrameCount = 0;
        int graphicsFrameCount = 0;
        bool clocksEnabled = true;
        #endregion
        #region Graphics
        private float[,] densityField;
        private Bitmap displayBitmap;
        private float graphicsRefreshRate;

        private Brush[] colours = { Brushes.Red, Brushes.Orange, Brushes.Yellow, Brushes.Green, Brushes.Blue, Brushes.Purple };
        private float rad = 5f;
        #endregion
        #region Simulation
        #region Simulation Settings
        private float smoothingRadius;
        private float sqrSmoothingRad;
        private float dt; // time interval between frames
        private float viscosityMultiplier;
        #endregion
        #region Particles
        private Particle[] particles;
        private Vector2[] newVelocities;
        #endregion
        #region Cells & Walls
        private float cellWidth;
        private int cellCount;
        private QuickSorter sorter = new QuickSorter();
        private (int offsetX, int offsetY)[] cellOffsets = new (int, int)[]
        {
            (-1, -1), (0, -1), (1, -1),
            (-1, 0),  (0, 0),  (1, 0),
            (-1, 1),  (0, 1),  (1, 1)
        };

        private (int pIndex, int cellKey)[] cellKeys;
        private int[] startIndexes;
        #endregion
        #region Constants
        float pi = 3.1415927f;
        float g = 9.81f; 

        float SOS = 500f; // speed of sound
        float restDensity = 150f; // rest density of fluid
        #endregion
        #endregion

        // Constructor
        public Simulation(MainMenu mainMenu,
            int graphicsFrameInterval,
            float smoothingRadius, int simulationFrameInterval, float viscosityMultiplier,
            int particleCount, float particleMass,
            float SOS, float restDensity)
        {
            this.mainMenu = mainMenu;
            InitializeComponent();
            #region Graphics
            GraphicsClock.Interval = graphicsFrameInterval;
            graphicsRefreshRate = graphicsFrameInterval / 1000;
            #region Dev Graphics
            this.Paint += new PaintEventHandler(PaintParticles);
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true);
            #endregion
            #endregion
            #region Simulation
            #region Simulation Settings
            this.smoothingRadius = smoothingRadius;
            sqrSmoothingRad = smoothingRadius * smoothingRadius;

            SimulationClock.Interval = simulationFrameInterval;
            dt = simulationFrameInterval / 1000f;
            this.viscosityMultiplier = viscosityMultiplier;
            #endregion
            #region Particles
            particles = new Particle[particleCount];
            Random rng = new Random();
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i] = new Particle(particleMass, gradientW(new Vector2(
                    rng.Next(0, this.ClientSize.Width),
                    rng.Next(0, this.ClientSize.Height)
                    )), Vector2.Zero);
            }
            newVelocities = new Vector2[particleCount];
            #endregion
            #region Cells & Walls
            cellWidth = smoothingRadius;
            cellCount = (this.ClientSize.Width / (int)cellWidth + 1) * (this.ClientSize.Height / (int)cellWidth + 1);
            cellKeys = new (int pIndex, int cellKey)[particleCount];
            startIndexes = new int[cellCount];
            #endregion
            #region Constants
            this.SOS = SOS;
            this.restDensity = restDensity;
            #endregion
            #endregion
        }


        #region Simulation Loop
        private void SimulationClock_Tick(object sender, EventArgs e)
        {
            simulationFrameCount++;
            // save previous position then update pos using velocity (predicted position)
            Parallel.For(0, particles.Length, i =>
            {
                particles[i].predictPosition(dt, g);
                wallCollisionCorrection(particles[i]);
            });

            clearCellInfo();
            updateCellInfo();

            // find neighbours, density, pressure
            Parallel.For(0, particles.Length, i =>
            {
                List<Particle> neighbours = getNeighbours(particles[i].Pos());
                particles[i].appendNeighbours(neighbours);

                computeDensity(particles[i]);
                computePressure(particles[i]);
            });
            wipeNewVelocities();
            // pressure force, viscosity
            Parallel.For(0, particles.Length, i =>
            {
                Vector2 acceleration = Vector2.Zero; 
                acceleration += computePressureAccel(particles[i]);
                acceleration += computeViscosityAccel(particles[i]);
                newVelocities[i] = acceleration * dt;
            });

            // apply velocities & calculate new positions
            Parallel.For(0, particles.Length, i =>
            {
                particles[i].addVelocity(newVelocities[i]);
                particles[i].calculateNewPos(dt);
            });
        }
        #endregion
        #region Graphics Loop
        private void GraphicsClock_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            graphicsFrameCount++;

            txb_D_SimulationFrameCount.Text = Convert.ToString(simulationFrameCount);
            txb_D_GraphicsFrameCount.Text = Convert.ToString(graphicsFrameCount);
        }
        #endregion

        #region Simulation
        #region Kernels
        public float W(float r)
        {
            float q = r / smoothingRadius;
            float sig = 1f / (pi * sqrSmoothingRad);

            if (q < 1)
            {
                return sig * (1 - 3 / 2 * (q * q) + 3 / 4 * (q * q * q));
            }
            else if (q < 2)
            {
                return sig * (1 / 4 * (2 - q) * (2 - q) * (2 - q));
            }
            return 0;
        }

        public Vector2 gradientW(Vector2 Rij)
        {
            float r = Rij.Length();
            if (r == 0) return Vector2.Zero;

            float q = r / smoothingRadius;
            float sig = 1f / (pi * sqrSmoothingRad);

            float grad;
            if (q < 1)
            {
                grad = 3 / 4 * q * (3 * q - 4);
            }
            else if (q < 2)
            {
                grad = -3 / 4 * (2 - q) * (2 - q);
            }
            else
            {
                return Vector2.Zero;
            }
            return sig * (grad / smoothingRadius) * (Rij / r);
        }

        public float laplacW(Vector2 Rij)
        {
            float r = Rij.Length();
            float q = r / smoothingRadius;
            float sig = 1f / (pi * sqrSmoothingRad);

            if (r < 1)
            {
                return sig * ((27 / 4 * q) - 6) / (sqrSmoothingRad);
            }
            else if (r < 2)
            {
                return sig * (3 / 2 * q - 3) / (sqrSmoothingRad);
            }
            else
            {
                return 0;
            }
        }
        #endregion
        #region Particle Handling
        public List<Particle> getNeighbours(Vector2 samplePoint)
        {
            List<Particle> nearbyParticles = new List<Particle>();

            (int cx, int cy) centreCell = getCell(samplePoint);
            float sqrRad = smoothingRadius * smoothingRadius;

            foreach((int offsetX, int offsetY) in cellOffsets)
            {
                int key = createHashKey(getCell(new Vector2(centreCell.cx + offsetX, centreCell.cy + offsetY)));
                int startIndex = startIndexes[key];

                for (int i = startIndex; i < cellKeys.Length; i++)
                {
                    if (i < 0) continue;
                    if (cellKeys[i].cellKey != key) break;

                    int pIndex = cellKeys[i].pIndex;
                    float sqrDist = (particles[pIndex].Pos() - samplePoint).LengthSquared();
                    if (sqrDist < sqrRad)
                    {
                        nearbyParticles.Add(particles[pIndex]);
                    }
                }
            }
            return nearbyParticles;
        }
        public void wipeNewVelocities()
        {
            newVelocities = new Vector2[particles.Length];
        }
        public void wallCollisionCorrection(Particle particle)
        {
            Vector2 pos = particle.Pos();
            Vector2 vel = particle.Vel();
            if (pos.X < 0)
            {
                pos.X = 0;
                vel.X = -vel.X;
            }
            else if (pos.X > this.ClientSize.Width)
            {
                pos.X = this.ClientSize.Width;
                vel.X *= -vel.X;
            }
            if (pos.Y < 0)
            {
                pos.Y = 0;
                vel.Y *= -vel.Y;
            }
            else if (pos.Y > this.ClientSize.Height)
            {
                pos.Y = this.ClientSize.Height;
                vel.Y *= -vel.Y;
            }
            particle.setPos(pos);
            particle.setVel(vel);
        }
        #endregion
        #region Physics
        public void computeDensity(Particle particle)
        {
            float density = 0f;
            List<Particle> neighbours = particle.getNeighbours();
            for (int i = 0; i < neighbours.Count; i++)
            {
                float r = Vector2.Distance(particle.Pos(), neighbours[i].Pos());
                float Inf = W(r);
                density += neighbours[i].Mass() * Inf;
            }
            particle.setDensity(density);
        }

        public void computePressure(Particle particle)
        {
            float P = SOS * SOS * (particle.Density() - restDensity);
            particle.setPressure(P);
        }

        public Vector2 computePressureAccel(Particle particle)
        {
            List<Particle> nearbyParticles = particle.getNeighbours();
            Vector2 acceleration = Vector2.Zero;
            for (int i = 0; i < nearbyParticles.Count; i++)
            {
                Vector2 pressureGrad = gradientW(particle.Pos() - nearbyParticles[i].Pos());
                float symPressureForce = particle.Pressure() / particle.SqrDensity() 
                    + nearbyParticles[i].Pressure() / nearbyParticles[i].SqrDensity();
                acceleration += nearbyParticles[i].Mass() * symPressureForce * pressureGrad;
            }
            return -acceleration;
        }

        public Vector2 computeViscosityAccel(Particle particle)
        {
            List<Particle> nearbyParticles = particle.getNeighbours();
            Vector2 acceleration = Vector2.Zero;
            for (int i = 0; i < nearbyParticles.Count; i++)
            {
                Vector2 velDiff = nearbyParticles[i].Vel() - particle.Vel();
                Vector2 velComponant = velDiff / nearbyParticles[i].Density();
                float laplacian = laplacW(particle.Pos() - nearbyParticles[i].Pos());
                acceleration += nearbyParticles[i].Mass() * velComponant * laplacian;
            }
            return acceleration * viscosityMultiplier;
        }
        #endregion
        #endregion
        #region Cells
        public void updateCellInfo()
        {
            Parallel.For(0, particles.Length, i =>
            {
                int hashKey = createHashKey(getCell(particles[i].Pos()));
                cellKeys[i] = (i, hashKey);
            });
            cellKeys = sorter.sort(cellKeys);
            updateStartIndexes();
        }

        public (int cx, int cy) getCell(Vector2 pos)
        {
            int cx = (int)(pos.X / cellWidth);
            int cy = (int)(pos.Y / cellWidth);
            return (cx, cy);
        }

        public int createHashKey((int cx, int cy) cell)
        {
            int hash = (int)(cell.cx * 8243 + cell.cy * 9049);
            return hash % particles.Length;
        }
        public void updateStartIndexes()
        {
            startIndexes = new int[cellCount];
            int previousKey = -1;
            Parallel.For(0, particles.Length, i =>
            {
                int cellKey = cellKeys[i].cellKey;
                if (cellKey != previousKey)
                {
                    startIndexes[cellKey] = i;
                    previousKey = cellKey;
                }
            });
        }

        public void clearCellInfo()
        {
            cellKeys = new (int pIndex, int cellKey)[particles.Length];
            for (int i = 0; i < cellCount; i++) startIndexes[i] = -1;
        }
        #endregion

        #region Graphics
        private void PaintParticles(object sender, PaintEventArgs e)
        {
            // graphics settings
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // wipe previous frame
            e.Graphics.Clear(this.BackColor);

            // draw new frame

            for (int i = 0; i < particles.Length; i++)
            {
                e.Graphics.FillEllipse(colours[i % 6], particles[i].Pos().X - rad, particles[i].Pos().Y - rad, rad * 2, rad * 2);
            }
        }
        #endregion
        #region GUI
        private void PauseSim_btn_Click(object sender, EventArgs e)
        {
            if (clocksEnabled)
            {
                SimulationClock.Enabled = false;
                GraphicsClock.Enabled = false;
                clocksEnabled = false;
            }
            else
            {
                SimulationClock.Enabled = true;
                GraphicsClock.Enabled = true;
                clocksEnabled = true;
            }
        }

        private void EndSim_btn_Click(object sender, EventArgs e)
        {
            mainMenu.Show();
            this.Close();
        }

        #endregion
    }
}