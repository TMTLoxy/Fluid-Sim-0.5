using Fluid_Sim_0._4;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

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
        #region BitMap Data
        private int displayType; // 0 - density, 1 - velocity

        private float[] splatTexture;
        private float[] densityBuffer;
        private float densityFloor;

        private float[] speedBuffer;
        private float[] weightBuffer;
        private float maxExpectedSpeed = 200f;

        private int bufferWidth;
        private int bufferHeight;
        private byte[] pixelBuffer;

        private Bitmap displayBitmap;
        private BitmapData displayData;
        private int stride;

        private int pixelsPerSamplePixel; // ratio between buffer res and pixel res, figure out getting it later
        private int textureWidth;
        #endregion

        private float graphicsRefreshRate;
        private int displayWidth;
        private int displayHeight;
        private float gSmoothingRad_Cells;

        #region Drawing
        private Brush[] colours = { Brushes.Red, Brushes.Orange, Brushes.Yellow, Brushes.Green, Brushes.Blue, Brushes.Purple };
        private Brush semiTra = new SolidBrush(Color.FromArgb(128, 0, 0, 255));
        private Brush objectBrush = new SolidBrush(Color.Gray);
        private float rad = 2f;
        #endregion
        #endregion
        #region Simulation
        #region Simulation Settings
        private SimulationMode simMode;
        private List<Particle> particlesToRecycle = new List<Particle>();
        private float windSpeed = 20f;

        private float smoothingRadius;
        private float sqrSmoothingRad;
        private float dt; // time interval between frames
        private float viscosityMultiplier;

        Random rng = new Random();
        #endregion
        #region Particles
        private Particle[] particles;
        private Vector2[] newVelocities;
        private float particleMass;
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
        #region Objects
        List<SDFObject> objects = new List<SDFObject>();
        #endregion
        #region Constants
        float pi = 3.1415927f;

        float g;
        float SOS;
        float restDensity;
        #endregion
        #endregion

        // Constructor
        public Simulation(MainMenu mainMenu, SimulationSettings settings, GraphicsSettings gSettings)
        {
            this.smoothingRadius = settings.smoothingRadius;
            sqrSmoothingRad = smoothingRadius * smoothingRadius;

            this.mainMenu = mainMenu;
            InitializeComponent();
            #region Graphics
            graphicsRefreshRate = gSettings.refreshRate;
            GraphicsClock.Interval = (int)((1 / gSettings.refreshRate) * 1000);

            pixelsPerSamplePixel = (int)Math.Pow(2, 4 - gSettings.resolution);
            gSmoothingRad_Cells = gSettings.smoothingRadius / pixelsPerSamplePixel;
            int kernelRadius = (int)Math.Ceiling(2f * gSmoothingRad_Cells);
            textureWidth = 2 * kernelRadius + 1;

            displayWidth = this.ClientSize.Width;
            displayHeight = this.ClientSize.Height;
            bufferWidth = (int)(displayWidth / pixelsPerSamplePixel);
            bufferHeight = (int)(displayHeight / pixelsPerSamplePixel);

            

            splatTexture = calculateSplatTexture();
            float sum = 0;
            for (int i = 0; i < splatTexture.Length; i++)
                sum += splatTexture[i];

            displayBitmap = new Bitmap(displayWidth, displayHeight, PixelFormat.Format32bppArgb);

            densityBuffer = new float[bufferHeight * bufferWidth];

            speedBuffer = new float[bufferHeight * bufferWidth];
            weightBuffer = new float[bufferHeight * bufferWidth];
            #region Dev Graphics
            this.Paint += new PaintEventHandler(displaySimulation);
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true);
            #endregion
            #endregion
            #region Simulation
            #region Simulation Settings
            // smoothing radius
            // sqr smoothing radius

            SimulationClock.Interval = (int)((1 / settings.refreshRate) * 1000);
            dt = 1 / settings.refreshRate;
            viscosityMultiplier = settings.viscosityMultiplier;

            simMode = settings.Mode;
            #endregion
            #region Particles
            particles = new Particle[gSettings.particleCount];
            particleMass = settings.particleMass;

            initializeParticlePositions();

            newVelocities = new Vector2[gSettings.particleCount];
            #endregion
            #region Cells & Walls
            cellWidth = smoothingRadius;
            cellCount = (this.ClientSize.Width / (int)cellWidth + 1) * (this.ClientSize.Height / (int)cellWidth + 1);
            cellKeys = new (int pIndex, int cellKey)[gSettings.particleCount];
            startIndexes = new int[cellCount];

            #endregion
            #region Objects
            objects.Add(new SDFCircle(new Vector2(displayWidth / 2, displayHeight / 2), 50));
            // objects.Add(new SDFBox(new Vector2(displayWidth / 4 + 100, displayHeight / 2), 50, 250));
            // objects.Add(new SDFCircle(new Vector2(displayWidth / 2, displayHeight - displayHeight / 4), 25));
            // objects.Add(new SDFBox(new Vector2(displayWidth / 2, displayHeight / 2), 200, 20));
            #endregion
            #region Constants
            SOS = settings.SOS;
            restDensity = settings.restDensity;
            densityFloor = restDensity * 0.07f;
            g = settings.gravity;
            #endregion
            #endregion
        }


        #region Simulation Loop
        private void SimulationClock_Tick(object sender, EventArgs e)
        {
            simulationFrameCount++;
            clearNewVelocities();
            clearParticlesToRecycle();



            // save previous position then update pos using velocity (predicted position)
            Parallel.For(0, particles.Length, i =>
            {
                particles[i].predictPosition(dt);
                // wall collisions
                // SDFObjectCollisionCorrection(particles[i]);
            });



            clearCellInfo();
            updateCellInfo();
            // writeCellKeys();
            // hashUsedCheck();



            // find neighbours, density, pressure
            Parallel.For(0, particles.Length, i =>
            {
                List<Particle> neighbours = getNeighbours(particles[i].Pos());
                particles[i].appendNeighbours(neighbours);

                // Debug.WriteLine($"particles near {i}: {neighbours.Count}");

                computeDensity(particles[i]);
                computePressure(particles[i]);
                // densityPressureCheck(i);
                calculateSpeed(particles[i]);
                
            });



            // pressure force, viscosity
            Parallel.For(0, particles.Length, i =>
            {
                //calculateRelativeVelocity(particles[i]);
                Vector2 acceleration = Vector2.Zero;
                Vector2 pressureAccel = computePressureAccel(particles[i]);
                Vector2 ViscosityAccel = computeViscosityAccel(particles[i]);
                acceleration = pressureAccel + ViscosityAccel + new Vector2(0, g);
                newVelocities[i] = acceleration * dt;

                // pressureViscosityAccelCheck(i, pressureAccel, ViscosityAccel);
            });



            // apply velocities & calculate new positions
            Parallel.For(0, particles.Length, i =>
            {
                
                particles[i].addVelocity(newVelocities[i]);
                
                wallCollisionCorrection(particles[i]);
                SDFObjectCollisionCorrection(particles[i]);

                particles[i].calculateNewPos(dt);
            });

            recycleParticles();
        }
        #endregion
        #region Graphics Loop
        private void GraphicsClock_Tick(object sender, EventArgs e)
        {
            clearParameterBuffer();

            computeFields();

            displayData = displayBitmap.LockBits(new Rectangle(0, 0, displayWidth, displayHeight),
                ImageLockMode.WriteOnly,
                displayBitmap.PixelFormat);
            stride = displayData.Stride;
            if (pixelBuffer == null || pixelBuffer.Length != bufferHeight * stride)
            {
                pixelBuffer = new byte[bufferHeight * stride * pixelsPerSamplePixel];
            }

            if (displayType < 1) densityBufferToPixelBuffer();
            else if (displayType < 2) speedBufferToPixelBuffer();

            Marshal.Copy(pixelBuffer, 0, displayData.Scan0, pixelBuffer.Length);
            displayBitmap.UnlockBits(displayData);

            #region GUI
            graphicsFrameCount++;
            txbD_SimulationFrameCount.Text = Convert.ToString(simulationFrameCount);
            txbD_GraphicsFrameCount.Text = Convert.ToString(graphicsFrameCount);
            #endregion

            this.Refresh();
        }
        #endregion

        #region Simulation
        #region Kernels
        public float W(float r)
        {
            float q = r / smoothingRadius;
            float sig = 10f / (7f * pi * sqrSmoothingRad);
            // Debug.WriteLine($"q: {q}");
            // Debug.WriteLine($"sig: {sig}");

            if (q < 1)
            {
                return sig * (1 - 1.5f * (q * q) + 0.75f * (q * q * q));
            }
            else if (q < 2)
            {
                return sig * (0.25f * (2 - q) * (2 - q) * (2 - q));
            }
            return 0;
        }

        public Vector2 gradientW(Vector2 Rij)
        {
            float r = Rij.Length();
            // Debug.WriteLine($"Grad r = {r}");

            if (r == 0) return Vector2.Zero;

            float q = r / smoothingRadius;
            float sig = 10f / (7f * pi * sqrSmoothingRad);

            if (r < 0.25f)
            {
                return (Rij / r) * sig / smoothingRadius;
            }

            float grad;
            if (q < 1)
            {
                //Debug.WriteLine("G, <1");
                //Debug.WriteLine($"q: {q}");
                grad = 2.25f * q * q - (3 * q); // 
                //Debug.WriteLine($"grad: {grad}");
            }
            else if (q < 2)
            {
                //Debug.WriteLine("G, <2");
                grad = -0.75f * (2 - q) * (2 - q);
            }
            else
            {
                //Debug.WriteLine("G, >2");
                return Vector2.Zero;
            }


            //Debug.WriteLine($"sig: {sig}, grad/SR: {grad / smoothingRadius}, Rij/r: {Rij / r}");
            return sig * (grad / smoothingRadius) * (Rij / r);
        }

        public float laplacW(Vector2 Rij)
        {
            float r = Rij.Length();
            float q = r / smoothingRadius;
            float sig = 10f / (7f * pi * sqrSmoothingRad);


            // Debug.WriteLine($"Laplac r = {r}");

            if (q < 1)
            {
                //Debug.WriteLine("L, <1");
                return sig * ((6.75f * q) - 6) / (sqrSmoothingRad);
            }
            else if (q < 2)
            {
                //Debug.WriteLine("L, <2");
                return sig * (1.5f * q - 3) / (sqrSmoothingRad);
            }
            else
            {
                //Debug.WriteLine("L, >2");
                return 0;
            }
        }
        #endregion
        #region Particle Handling
        public List<Particle> getNeighbours(Vector2 samplePoint)
        {
            List<Particle> nearbyParticles = new List<Particle>();

            (int cx, int cy) = getCell(samplePoint);
            if (cx < 0 || cy < 0) return nearbyParticles;

            foreach ((int offsetX, int offsetY) in cellOffsets)
            {
                int key = createHashKey((cx + offsetX, cy + offsetY));
                int startIndex = startIndexes[key];

                for (int i = startIndex; i < cellKeys.Length; i++)
                {
                    if (startIndex == -1) continue;
                    if (cellKeys[i].cellKey != key) break;

                    int pIndex = cellKeys[i].pIndex;
                    float sqrDist = (particles[pIndex].Pos() - samplePoint).LengthSquared();
                    if (sqrDist < sqrSmoothingRad)
                    {
                        nearbyParticles.Add(particles[pIndex]);
                    }
                }
            }
            return nearbyParticles;
        }
        public void clearNewVelocities()
        {
            newVelocities = new Vector2[particles.Length];
        }
        public void wallCollisionCorrection(Particle particle)
        {
            if (simMode == SimulationMode.FreePlay) freePlayWallCollision(particle);
            else if (simMode == SimulationMode.WindTunnel) windTunnelWallCollision(particle);
        }

        public void freePlayWallCollision(Particle particle)
        {
            Vector2 pos = particle.Pos();
            Vector2 vel = particle.Vel();
            if (pos.X < 0)
            {
                pos.X = 5;
                if (vel.X < 0) vel.X = 0;
            }
            else if (pos.X > displayWidth)
            {
                pos.X = displayWidth - 5;
                if (vel.X > 0) vel.X = 0;
            }
            if (pos.Y < 0)
            {
                pos.Y = 5;
                if (vel.Y < 0) vel.Y = 0;
            }
            else if (pos.Y > displayHeight)
            {
                pos.Y = displayHeight - 5;
                if (vel.Y > 0) vel.Y = 0;
            }
            particle.setPos(pos);
            particle.setVel(vel);
        }
        public void windTunnelWallCollision(Particle particle)
        {
            Vector2 pos = particle.Pos();
            Vector2 vel = particle.Vel();
            if (pos.X < 0)
            {
                pos.X = 5;
                if (vel.X < 0) vel.X = 0;
            }
            else if (pos.X > displayWidth)
            {
                particle.markForRecycle();
            }
            if (pos.Y < 0)
            {
                pos.Y = 5;
                if (vel.Y < 0) vel.Y = 0;
            }
            else if (pos.Y > displayHeight)
            {
                pos.Y = displayHeight - 5;
                if (vel.Y > 0) vel.Y = 0;
            }

            if (pos.X < 20)
            {
                vel.X = windSpeed;
            }
            particle.setPos(pos);
            particle.setVel(vel);
        }
        public void recycleParticles()
        {
            for (int i = 0; i < particles.Length; i++)
            {
                if (particles[i].NeedsRecycle())
                {
                    particles[i].setPos(new Vector2(5, rng.Next(0, displayHeight)));
                    particles[i].setVel(new Vector2(windSpeed, 0));
                    particles[i].unmarkForRecycle();
                }
            }
        }
        public void clearParticlesToRecycle()
        {
            particlesToRecycle = new List<Particle>();
        }

        public void initializeParticlePositions()
        {
            if (simMode == SimulationMode.WindTunnel)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    float x = rng.Next(0, displayWidth);
                    float y = rng.Next(0, displayHeight);

                    float vx = windSpeed;
                    float vy = rng.Next(-5, 5);

                    particles[i] = new Particle(particleMass, new Vector2(x, y), new Vector2(vx, vy));
                }
            }
            else if (simMode == SimulationMode.FreePlay)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    float x = rng.Next(displayWidth / 4, (displayWidth * 3) / 4);
                    float y = rng.Next(0, displayHeight / 4);

                    float vx = rng.Next(-5, 5);
                    float vy = rng.Next(-5, 5);

                    particles[i] = new Particle(particleMass, new Vector2(x, y), new Vector2(vx, vy));
                }
            }
        }
        #endregion
        #region Physics
        public void computeDensity(Particle particle)
        {
            Vector2 pos = particle.Pos();
            float density = 0f;
            List<Particle> neighbours = particle.getNeighbours();
            for (int i = 0; i < neighbours.Count; i++)
            {
                Vector2 d = pos - neighbours[i].Pos();
                float r = d.Length();
                if (r < 2f) particle.setPos(pos - d * 2);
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
                //Debug.WriteLine($"Pressure grad: {pressureGrad}");
                float symPressureForce = particle.Pressure() / particle.SqrDensity()
                    + nearbyParticles[i].Pressure() / nearbyParticles[i].SqrDensity();
                acceleration += nearbyParticles[i].Mass() * symPressureForce * pressureGrad;
            }
            return acceleration;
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
            return -acceleration * viscosityMultiplier;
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
            // checkCellKeyValues();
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
            int key = hash % cellCount;
            if (key < 0) key += cellCount;
            return key;
        }
        public void updateStartIndexes()
        {
            int previousKey = -1;
            for (int i = 0; i < cellKeys.Length; i++)
            {
                int cellKey = cellKeys[i].cellKey;
                if (cellKey > previousKey)
                {
                    startIndexes[cellKey] = i;
                    previousKey = cellKey;
                }
            }
            ;
        }

        public void clearCellInfo()
        {
            cellKeys = new (int pIndex, int cellKey)[particles.Length];
            for (int i = 0; i < cellCount; i++) startIndexes[i] = -1;
        }
        #endregion
        #region Objects
        public void SDFObjectCollisionCorrection(Particle particle)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                float dist = (particle.Pos() - objects[i].getCentre()).Length();
                if (dist < objects[i].getBoundaryRadius())
                {
                    (Vector2 correctionVector, float SDF) = objects[i].SDF(particle.Pos());
                    if (SDF < 0)
                    {
                        particle.appendPos(correctionVector);
                        appendVelocity(particle, correctionVector);
                    }
                }
                
            }
        }
        public void appendVelocity(Particle particle, Vector2 correctionVector)
        {
            Vector2 vel = particle.Vel();
            Vector2 n = Vector2.Normalize(correctionVector);
            float vn = Vector2.Dot(vel, n);

            if (vn < 0)
            {
                vel -= vn * n;
                particle.setVel(vel);
            }
        }
        #endregion

        #region Graphics

        #region compute fields
        public void computeFields()
        {
            if (displayType < 1) computeDensityField();
            else if (displayType < 2) computeSpeedField();
        }

        public void computeDensityField()
        {
            for (int i = 0; i < particles.Length; i++)
            {
                overlayDensitySplatOnBuffer(particles[i]);
            }
        }
        public void computeSpeedField()
        {
            for (int i = 0; i < particles.Length; i++)
            {
                overlaySpeedSplatOnBuffer(particles[i]);
            }


            for (int i = 0; i < speedBuffer.Length; i++)
            {
                if (weightBuffer[i] > 0) speedBuffer[i] /= weightBuffer[i];
            }
        }
        #endregion
        #region Bitmap Handling
        public float graphicsKernel(float r_Cells)
        {
            float x = r_Cells / gSmoothingRad_Cells;
            if (x < 2)
            {
                return (float)Math.Exp(-x * x);
            }
            else return 0;
        }
        #region Density
        public void overlayDensitySplatOnBuffer(Particle particle)
        {
            Vector2 pos = particle.Pos();
            (int cxG, int cyG) = ((int)(pos.X / pixelsPerSamplePixel), (int)(pos.Y / pixelsPerSamplePixel));
            (int sxG, int syG) = (cxG - textureWidth / 2, cyG - textureWidth / 2);

            int xMin = Math.Max(0, sxG);
            int xMax = Math.Min(bufferWidth, sxG + textureWidth);
            int yMin = Math.Max(0, syG);
            int yMax = Math.Min(bufferHeight, syG + textureWidth);

            for (int y = yMin; y < yMax; y++)
            {
                for (int x = xMin; x < xMax; x++)
                {
                    densityBuffer[x + y * bufferWidth] += particleMass * splatTexture[(x - sxG) + (y - syG) * textureWidth];
                }
            }
        }
        public void densityBufferToPixelBuffer()
        {
            float minD = densityFloor;
            float maxD = restDensity * 3f;

            float invRange = 1.0f / (maxD - minD);

            for (int by = 0; by < bufferHeight; by++)
            {
                int densityRow = by * bufferWidth;
                int pyMin = by * pixelsPerSamplePixel;

                for (int bx = 0; bx < bufferWidth; bx++)
                {
                    int pxMin = bx * pixelsPerSamplePixel;

                    float d = densityBuffer[densityRow + bx];
                    float n = (d - minD) * invRange;
                    
                    n = (float)Math.Pow(n, 0.5f);
                    //n = Math.Min(Math.Max(0f, n), 1f);

                    byte v = (byte)(n * 255f);

                    for (int dy = 0; dy < pixelsPerSamplePixel; dy++)
                    {
                        int py = pyMin + dy;
                        if (py >= displayHeight) continue;
                        int pixelRow = py * stride;

                        for (int dx = 0; dx < pixelsPerSamplePixel; dx++)
                        {
                            int px = pxMin + dx;
                            if (px >= displayWidth) continue;

                            int i = pixelRow + px * 4;
                            pixelBuffer[i + 0] = v;   // B
                            pixelBuffer[i + 1] = v;   // G
                            pixelBuffer[i + 2] = v;   // R
                            pixelBuffer[i + 3] = 255; // A
                        }
                    }
                }
            }
        }
        #endregion
        #region Velocity
        public void calculateSpeed(Particle particle)
        {
            particle.setSpeed(particle.Vel().Length());
        }
        public void calculateRelativeVelocity(Particle particle)
        {
            List<Particle> neighbours = particle.getNeighbours();
            float speed = particle.Speed();
            float avgSpeed = 0;

            for (int i = 0; i < neighbours.Count; i++)
            {
                avgSpeed += neighbours[i].Speed();
            }
            avgSpeed /= neighbours.Count;
            particle.setRelativeSpeed(speed - avgSpeed);
        }

        public void overlaySpeedSplatOnBuffer(Particle particle)
        {
            Vector2 pos = particle.Pos();
            //float relativeSpeed = particle.RelativeSpeed();
            float speed = particle.Speed();
            (int cxG, int cyG) = ((int)(pos.X / pixelsPerSamplePixel), (int)(pos.Y / pixelsPerSamplePixel));
            (int sxG, int syG) = (cxG - textureWidth / 2, cyG - textureWidth / 2);

            int xMin = Math.Max(0, sxG);
            int xMax = Math.Min(bufferWidth, sxG + textureWidth);
            int yMin = Math.Max(0, syG);
            int yMax = Math.Min(bufferHeight, syG + textureWidth);

            for (int y = yMin; y < yMax; y++)
            {
                for (int x = xMin; x < xMax; x++)
                {
                    float weight = splatTexture[(x - sxG) + (y - syG) * textureWidth];
                    speedBuffer[x + y * bufferWidth] += speed * weight;
                    weightBuffer[x + y * bufferWidth] += weight;
                }
            }
        }
        public void speedBufferToPixelBuffer()
        {
            for (int by = 0; by < bufferHeight; by++)
            {
                int speedBufferRow = by * bufferWidth;
                int pyMin = by * pixelsPerSamplePixel;

                for (int bx = 0; bx < bufferWidth; bx++)
                {
                    int pxMin = bx * pixelsPerSamplePixel;
                    int idx = speedBufferRow + bx;

                    float speed = speedBuffer[idx];
                    float n = speed / maxExpectedSpeed;
                    //n = Math.Min(Math.Max(0f, n), 1f);

                    // gamma
                    n = (float)Math.Sqrt(n);

                    byte b = (byte)(255f * n);
                    byte g = (byte)(255f * (1f - Math.Abs(n - 0.5f) * 2f));
                    //byte g = (byte)(255f * (1f - n));
                    byte r = (byte)(255f * (1f - n));

                    for (int dy = 0; dy < pixelsPerSamplePixel; dy++)
                    {
                        int py = pyMin + dy;
                        if (py >= displayHeight) continue;
                        int pixelRow = py * stride;

                        for (int dx = 0; dx < pixelsPerSamplePixel; dx++)
                        {
                            int px = pxMin + dx;
                            if (px >= displayWidth) continue;

                            int i = pixelRow + px * 4;
                            pixelBuffer[i + 0] = b;   // B
                            pixelBuffer[i + 1] = g;   // G
                            pixelBuffer[i + 2] = r;   // R
                            pixelBuffer[i + 3] = 255; // A
                        }
                    }
                }
            }
        }
        #endregion
        public float[] calculateSplatTexture()
        {
            float[] texture = new float[textureWidth * textureWidth];
            float c = (textureWidth - 1) * 0.5f;

            for (int y = 0; y < textureWidth; y++)
            {
                for (int x = 0; x < textureWidth; x++)
                {
                    float dx = x - c;
                    float dy = y - c;
                    float r_Cells = (float)Math.Sqrt(dx * dx + dy * dy);

                    texture[x + y * textureWidth] = graphicsKernel(r_Cells);
                }
            }
            return texture;
        }


        public void clearParameterBuffer()
        {
            if (displayType < 1)
            {
               for (int i = 0; i < densityBuffer.Length; i++) densityBuffer[i] *= 0f;
            }
            else if (displayType < 2)
            {
                for (int i = 0; i < speedBuffer.Length; i++)
                {
                    weightBuffer[i] = 0f;
                    speedBuffer[i] = 0f;
                }
            }
        }
        #endregion
        #region Display
        private void displaySimulation(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            e.Graphics.Clear(this.BackColor);


            #region Draw Bitmap
            e.Graphics.DrawImage(displayBitmap, 0, 0);
            #endregion
            #region Draw Objects
            if (cb_showObjects.Checked)
            {
                for (int i = 0; i < objects.Count; i++)
                {
                    if (objects[i].getType() == 3)
                    {
                        SDFCircle circle = (SDFCircle)objects[i];
                        float radius = circle.getRadius();
                        Vector2 centre = circle.getCentre();
                        e.Graphics.FillEllipse(objectBrush, centre.X - radius, centre.Y - radius, radius * 2, radius * 2);
                    }
                    else if (objects[i].getType() == 2)
                    {
                        SDFBox box = (SDFBox)objects[i];
                        float height = box.getHeight();
                        float width = box.getWidth();
                        Vector2 centre = box.getCentre();
                        e.Graphics.FillRectangle(objectBrush, centre.X - width / 2, centre.Y - height / 2, width, height);
                    }
                }
            }
            #endregion
            #region Draw Particles
            bool showParticles = cb_showParticles.Checked;
            bool showInfluence = cb_showInfluence.Checked;
            if (showParticles & !showInfluence)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    e.Graphics.FillEllipse(colours[i % 6], particles[i].Pos().X - rad, particles[i].Pos().Y - rad, rad * 2, rad * 2);
                }
            }
            else if (!showParticles & showInfluence)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    e.Graphics.FillEllipse(semiTra, particles[i].Pos().X - rad * 4, particles[i].Pos().Y - rad * 4, smoothingRadius * 2, smoothingRadius * 2);
                }
            }
            else if (showParticles & showInfluence)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    e.Graphics.FillEllipse(colours[i % 6], particles[i].Pos().X - rad, particles[i].Pos().Y - rad, rad * 2, rad * 2);
                    e.Graphics.FillEllipse(semiTra, particles[i].Pos().X - rad * 4, particles[i].Pos().Y - rad * 4, smoothingRadius * 2, smoothingRadius * 2);
                }
            }
            #endregion
        }
        #endregion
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

        private void cb_DisplayDensity_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_DisplayDensity.Checked)
            {
                cb_DisplayVelocity.Checked = false;
                displayType = 0;
            }
        }
        private void cb_DisplayVelocity_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_DisplayVelocity.Checked)
            {
                cb_DisplayDensity.Checked = false;
                displayType = 1;
            }
        }
        #endregion
        #region Debug
        public void hashUsedCheck()
        {
            int occupied = 0;
            for (int i = 0; i < startIndexes.Length; i++)
                if (startIndexes[i] != -1) occupied++;

            Debug.WriteLine($"Occupied hash buckets: {occupied}");
        }

        public void checkCellKeyValues()
        {
            for (int i = 0; i < 20; i++)
            {
                Debug.WriteLine($"Cell Key: {cellKeys[i].cellKey}");
            }
        }

        public void writeCellKeys()
        {
            for (int i = 0; i < cellKeys.Length; i++)
            {
                Debug.WriteLine($"Particle Index: {cellKeys[i].pIndex}, Cell Key: {cellKeys[i].cellKey}");
            }
        }

        public void densityPressureCheck(int pIndex)
        {
            Debug.WriteLine($"P {pIndex} density: {particles[pIndex].Density()}");
            Debug.WriteLine($"P {pIndex} pressure: {particles[pIndex].Pressure()}");
        }

        public void pressureViscosityAccelCheck(int i, Vector2 pres, Vector2 visc)
        {
            Debug.WriteLine($"P {i} PresA: {pres}");
            Debug.WriteLine($"P {i} ViscA: {visc}");
        }

        #endregion
    }
}