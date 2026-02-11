using Fluid_Sim_0._4;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        private MainMenu mainMenu;
        private int simulationFrameCount = 0;
        private int graphicsFrameCount = 0;
        private bool clocksEnabled = true;

        #endregion


        #region Graphics

        private int displayWidth;
        private int displayHeight;

        private int pixelsPerSamplePixel;

        #region BitMap Data

        // 0 - density, 1 - pressure, 2 - velocity
        private int displayType;

        // a pre-computed array for all the values of the graphics smoothing kernel
        private float gSmoothingRad_Cells;
        private int textureWidth;
        private float[] splatTexture;

        // buffer info
        private int bufferWidth;
        private int bufferHeight;

        // parameter buffers
        private float[] densityBuffer;
        private float[] pressureBuffer;
        private float[] speedBuffer;

        private float maxExpectedPressure;
        private float maxExpectedSpeed;

        // weight buffers
        private float[] pressureWeightBuffer;
        private float[] speedWeightBuffer;

        private float pressureWeightThreshold = 0.5f;
        private float speedWeightThreshold = 0.5f;

        // background colour of display (used for pressure and velocity)
        private byte bgR = 255, bgG = 0, bgB = 0;

        // bitmap parameters: pixelBuffer, bitmap and stride
        private byte[] pixelBuffer;
        private Bitmap displayBitmap;
        private BitmapData displayData;
        private int stride;

        #endregion


        #region Drawing

        // particles
        private Brush[] colours = { Brushes.Red, Brushes.Orange, Brushes.Yellow, Brushes.Green, Brushes.Blue, Brushes.Purple };
        private float rad = 2f;

        // influence
        private Brush semiTra = new SolidBrush(Color.FromArgb(128, 0, 0, 255));

        // objects
        private Brush objectBrush = new SolidBrush(Color.Gray);

        #endregion

        #endregion



        #region Simulation

        #region Simulation Settings

        private SimulationMode simMode;

        private float windSpeed;

        private float g;
        private float SOS;
        private float restDensity;
        private float viscosityMultiplier;

        private float smoothingRadius;
        private float sqrSmoothingRad;

        private float dt;

        // mouse interation handling
        private bool clicking = false;
        private Vector2 mousePos;
        private float mouseInteractionRadius = 40;

        // sampler handling
        private bool sampling = false;
        private Vector2 samplerPos;
        private int sampleType = 0; // 0 - density, 1 - pressure, 2 - speed

        #endregion



        #region Particles

        private StartingPosition startingPos;

        private int particleCount;
        private float particleMass;

        private Particle[] particles;

        // these are buffers to hold the next frames velocities and diffused densities
        // as they are applied in a seperate loop to when they are calculated
        private Vector2[] newVelocities;
        private float[] diffusedDensityDiff;

        #endregion



        #region Cells & Objects

        private QuickSorter sorter = new QuickSorter();

        private float cellWidth;
        private int cellCount;

        // array for finding surrounding cells, its just a template for the search 
        private (int offsetX, int offsetY)[] cellOffsets = new (int, int)[]
        {
            (-1, -1), (0, -1), (1, -1),
            (-1, 0),  (0, 0),  (1, 0),
            (-1, 1),  (0, 1),  (1, 1)
        };

        private (int pIndex, int cellKey)[] cellKeys;
        private int[] startIndexes;

        private List<SDFObject> objects = new List<SDFObject>();

        #endregion



        #region Constants

        private Random rng = new Random();

        private float pi = 3.1415927f;
    
        private float eps = 1f;
        private float delta = 0.05f;

        #endregion

        #endregion



        // Constructor
        public Simulation(MainMenu mainMenu, SimulationSettings settings, GraphicsSettings gSettings, Preview preview)
        {
            this.mainMenu = mainMenu;
            InitializeComponent();
            KeyPreview = true;

            InitializeDisplay(gSettings);
            InitializeBuffers();

            #region Display Settings
            this.Paint += new PaintEventHandler(displaySimulation);
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true);
            #endregion

            InitializeSimulationSettings(settings);
            InitializeParticles(gSettings.particleCount, settings.particleMass);
            InitializeCellsAndObjects(preview);

            //parameterInputCheck();
            //objectParameterCheck(preview);
            //onlyShowFirstFrame();
        }

        #region Initialization

        private void InitializeDisplay(GraphicsSettings settings)
        {
            displayWidth = this.ClientSize.Width;
            displayHeight = this.ClientSize.Height;

            GraphicsClock.Interval = (int)(1000 / settings.refreshRate);

            pixelsPerSamplePixel = (int)Math.Pow(2, 4 - settings.resolution);

            gSmoothingRad_Cells = settings.smoothingRadius / pixelsPerSamplePixel;
            int kernelRadius = (int)Math.Ceiling(2f * gSmoothingRad_Cells);
            textureWidth = 2 * kernelRadius + 1;

            displayBitmap = new Bitmap(displayWidth, displayHeight, PixelFormat.Format32bppArgb);

            splatTexture = calculateSplatTexture();

            tt_sampler.SetToolTip(gb_Sampler,
                "Density dislpayed has been multiplied by 10^5" +
                "\nto display more cleanly");
        }


        private void InitializeBuffers()
        {
            bufferWidth = (int)(displayWidth / pixelsPerSamplePixel);
            bufferHeight = (int)(displayHeight / pixelsPerSamplePixel);

            int bufferLength = bufferWidth * bufferHeight;

            densityBuffer = new float[bufferLength];

            pressureBuffer = new float[bufferLength];
            pressureWeightBuffer = new float[bufferLength];

            speedBuffer = new float[bufferLength];
            speedWeightBuffer = new float[bufferLength];
        }


        private void InitializeSimulationSettings(SimulationSettings settings)
        {
            simMode = settings.Mode;
            startingPos = settings.StartingPosition;

            windSpeed = settings.windSpeed;
            maxExpectedSpeed = -0.01f * (windSpeed - 250f) * (windSpeed - 250f) + 800f;

            g = settings.gravity;
            restDensity = settings.restDensity;
            viscosityMultiplier = settings.viscosityMultiplier;

            SOS = settings.SOS;
            maxExpectedPressure = SOS * SOS * restDensity * 10;

            smoothingRadius = settings.smoothingRadius;
            sqrSmoothingRad = smoothingRadius * smoothingRadius;

            if (settings.refreshRate == 0) SimulationClock.Enabled = false;
            else
            {
                SimulationClock.Interval = (int)((1 / settings.refreshRate) * 1000);
                dt = 1 / settings.refreshRate;
            }
        }


        private void InitializeParticles(int particleCount, float particleMass)
        {
            this.particleCount = particleCount;
            particles = new Particle[particleCount];
            this.particleMass = particleMass;

            InitializeParticlePositions();

            newVelocities = new Vector2[particleCount];
            diffusedDensityDiff = new float[particleCount];
        }

        private void InitializeParticlePositions()
        {
            if (startingPos == StartingPosition.Random)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    float x = rng.Next(0, displayWidth);
                    float y = rng.Next(0, displayHeight);

                    float vx = windSpeed;
                    float vy = rng.Next(-5, 5);

                    particles[i] = new Particle(particleMass, new Vector2(x, y), new Vector2(vx, vy));
                }
                return;
            }

            if (startingPos == StartingPosition.Left)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    (Vector2 pos, Vector2 vel) = startingPosition(0, displayWidth / 4, 0, displayHeight);
                    particles[i] = new Particle(particleMass, pos, vel);
                }
                return;
            }

            if (startingPos == StartingPosition.Top)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    (Vector2 pos, Vector2 vel) = startingPosition(0, displayWidth, 0, displayHeight / 5);
                    particles[i] = new Particle(particleMass, pos, vel);
                }
                return;
            }

            if (startingPos == StartingPosition.Square)
            {
                for (int i = 0; i < particles.Length; i++)
                {
                    (Vector2 pos, Vector2 vel) = startingPosition(
                        (int)(displayWidth * 0.4f), (int)(displayWidth * 0.6f),
                        (int)(displayHeight * 0.2f), (int)(displayHeight * 0.4f));
                    particles[i] = new Particle(particleMass, pos, vel);
                }
            }
        }


        private (Vector2 pos, Vector2 vel) startingPosition(int minX, int maxX, int minY, int maxY)
        {
            float x = rng.Next(minX, maxX);
            float y = rng.Next(minY, maxY);
            Vector2 pos = new Vector2(x, y);

            float vx = rng.Next(-5, 5);
            float vy = rng.Next(-5, 5);
            Vector2 vel = new Vector2(vx, vy);

            return (pos, vel);
        }


        private void InitializeCellsAndObjects(Preview preview)
        {
            cellWidth = smoothingRadius;
            cellCount = (displayWidth / (int)cellWidth + 1) * (displayHeight / (int)cellWidth + 1);

            cellKeys = new (int pIndex, int cellKey)[particleCount];
            startIndexes = new int[cellCount];

            addObjects(preview);
        }

        #endregion



        private void SimulationClock_Tick(object sender, EventArgs e)
        {
            simulationFrameCount++;
            clearNewVelocities();

            //freezeSimulation(simulationFrameCount);

            // save previous position then update pos using velocity (predicted position)
            Parallel.For(0, particles.Length, i =>
            {
                particles[i].predictPosition(dt);
            });


            clearCellInfo();
            updateCellInfo();
            // writeCellKeys();
            // hashUsedCheck();


            // find neighbours
            Parallel.For(0, particles.Length, i =>
            {
                List<Particle> neighbours = getNeighbours(particles[i].Pos());
                particles[i].appendNeighbours(neighbours);

                // Debug.WriteLine($"particles near {i}: {neighbours.Count}");

                calculateSpeed(particles[i]);
            });


            // calculate densities and pressures
            densityCalculations();
            pressureCalculations();
            //densityPressureCheck(i);            


            // pressure and viscosity acceleration calculations
            Parallel.For(0, particles.Length, i =>
            {
                Vector2 acceleration = Vector2.Zero;
                Vector2 pressureAccel = computePressureAccel(particles[i]);
                Vector2 ViscosityAccel = computeViscosityAccel(particles[i]);
                acceleration = pressureAccel + ViscosityAccel + new Vector2(0, g);
                newVelocities[i] = acceleration * dt;

                //pressureViscosityAccelCheck(i, pressureAccel, ViscosityAccel);

                newVelocities[i] += XSPH(particles[i]);
            });


            // apply velocities & calculate new positions
            Parallel.For(0, particles.Length, i =>
            {
                
                particles[i].addVelocity(newVelocities[i]);
                
                wallCollisionCorrection(particles[i]);
                SDFObjectCollisionCorrection(particles[i]);
                mouseInteraction(particles[i]);

                particles[i].calculateNewPos(dt);
            });
            

            // teleport particles from right to left wall, used only in wind tunnel mode
            recycleParticles();
        }



        private void GraphicsClock_Tick(object sender, EventArgs e)
        {
            computeFields();

            computeBitmap();

            sampler();

            #region GUI

            graphicsFrameCount++;
            txbD_SimulationFrameCount.Text = Convert.ToString(simulationFrameCount);
            txbD_GraphicsFrameCount.Text = Convert.ToString(graphicsFrameCount);

            #endregion

            this.Refresh();
        }



        #region Simulation

        #region Kernels
        public float W(float r)
        {
            float normalisedDist = r / smoothingRadius;
            float sig = 10f / (7f * pi * sqrSmoothingRad);
            // Debug.WriteLine($"q: {q}");
            // Debug.WriteLine($"sig: {sig}");

            if (normalisedDist < 1)
            {
                return sig * (1 - 1.5f * (normalisedDist * normalisedDist) + 0.75f * (normalisedDist * normalisedDist * normalisedDist));
            }
            else if (normalisedDist < 2)
            {
                return sig * (0.25f * (2 - normalisedDist) * (2 - normalisedDist) * (2 - normalisedDist));
            }
            return 0;
        }


        public Vector2 gradientW(Vector2 Rij)
        {
            float r = Rij.Length();
            // Debug.WriteLine($"Grad r = {r}");

            if (r == 0) return Vector2.Zero;

            float normalisedDist = r / smoothingRadius;
            float sig = 10f / (7f * pi * sqrSmoothingRad);

            if (r < 0.25f)
            {
                return (Rij / r) * sig / smoothingRadius;
            }

            float grad;
            if (normalisedDist < 1)
            {
                //Debug.WriteLine($"normalisedDist: {normalisedDist}");
                grad = 2.25f * normalisedDist * normalisedDist - (3 * normalisedDist);
            }
            else if (normalisedDist < 2)
            {
                grad = -0.75f * (2 - normalisedDist) * (2 - normalisedDist);
            }
            else
            {
                return Vector2.Zero;
            }


            //Debug.WriteLine($"sig: {sig}, grad/SR: {grad / smoothingRadius}, Rij/r: {Rij / r}");
            return sig * (grad / smoothingRadius) * (Rij / r);
        }


        public float laplacW(Vector2 Rij)
        {
            float r = Rij.Length();
            float normalisedDist = r / smoothingRadius;
            float sig = 10f / (7f * pi * sqrSmoothingRad);


            // Debug.WriteLine($"Laplac r = {r}");

            if (normalisedDist < 1)
            {
                //Debug.WriteLine("L, <1");
                return sig * ((6.75f * normalisedDist) - 6) / (sqrSmoothingRad);
            }
            else if (normalisedDist < 2)
            {
                //Debug.WriteLine("L, <2");
                return sig * (1.5f * normalisedDist - 3) / (sqrSmoothingRad);
            }
            else
            {
                //Debug.WriteLine("L, >2");
                return 0;
            }
        }

        #endregion


        #region Particle Handling

        public void mouseInteraction(Particle particle)
        {
            // moves particles inside the mouse interaction radius to the edge of the radius as well as reflect velocities away from mouse
            // very similar to how particles interactions with a circle are handled
            if (clicking)
            {
                Vector2 toMouse = particle.Pos() - mousePos;
                float sqrDist = toMouse.X * toMouse.X + toMouse.Y * toMouse.Y;
                if (sqrDist < mouseInteractionRadius * mouseInteractionRadius)
                {
                    float dist = (float)Math.Sqrt(sqrDist);
                    Vector2 n = Vector2.Normalize(toMouse);
                    Vector2 correction = n * (mouseInteractionRadius - dist);
                    particle.appendPos(correction);

                    Vector2 vel = particle.Vel();
                    float vn = Vector2.Dot(vel, n);

                    if (vn < 0) 
                    {
                        vel -= 2f * vn * n;
                    }
                    vel += n * 100f;

                    particle.setVel(vel);
                }
            }
        }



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
                pos.X = 0;
                if (vel.X < 0) vel.X = 0;
            }
            else if (pos.X > displayWidth)
            {
                pos.X = displayWidth;
                if (vel.X > 0) vel.X = 0;
            }
            if (pos.Y < 0)
            {
                pos.Y = 0;
                if (vel.Y < 0) vel.Y = 0;
            }
            else if (pos.Y > displayHeight)
            {
                pos.Y = displayHeight;
                if (vel.Y > 0) vel.Y = 0;
            }
            particle.setPos(pos);
            particle.setVel(vel);
        }

        public void windTunnelWallCollision(Particle particle)
        {
            // this has the same function as free play collisions except it also moves particles on the right wall over to the left wall,
            // it gives them an initial speed as well as defining a small region where particles continuously gain speed
            Vector2 pos = particle.Pos();
            Vector2 vel = particle.Vel();
            if (pos.X < 0)
            {
                pos.X = 0;
                if (vel.X < 0) vel.X = 0;
            }
            else if (pos.X > displayWidth)
            {
                particle.markForRecycle();
            }
            if (pos.Y < 0)
            {
                pos.Y = 0;
                if (vel.Y < 0) vel.Y = 0;
            }
            else if (pos.Y > displayHeight)
            {
                pos.Y = displayHeight;
                if (vel.Y > 0) vel.Y = 0;
            }

            if (pos.X < 20)
            {
                vel.X += windSpeed;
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

        #endregion


        #region Physics

        public void densityCalculations()
        {
            // reset diffusedDensityDiff buffer
            for (int i = 0; i < particles.Length; i++)
            {
                diffusedDensityDiff[i] = 0;
            }
            
            Parallel.For(0, particles.Length, i =>
            {
                computeDensity(particles[i]);
            });

            // diffuse density
            Parallel.For(0, particles.Length, i =>
            {
                diffusedDensityDiff[i] = densityDiffusion(particles[i]);
            });
            
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].setDensity(particles[i].Density() + diffusedDensityDiff[i]);
            }
        }

        public void pressureCalculations()
        {
            Parallel.For(0, particles.Length, i =>
            {
                computePressure(particles[i]);
            });
        }


        public void computeDensity(Particle particle)
        {
            Vector2 pos = particle.Pos();
            float density = 0f;
            List<Particle> neighbours = particle.getNeighbours();
            for (int i = 0; i < neighbours.Count; i++)
            {
                Vector2 d = pos - neighbours[i].Pos();
                float r = d.Length();
                float Inf = W(r);
                density += neighbours[i].Mass() * Inf;
            }
            density += particle.Mass() * W(0);
            particle.setDensity(density);
        }


        public void computePressure(Particle particle)
        {
            float P = SOS * SOS * (particle.Density() - restDensity);
            particle.setPressure(P);
        }


        public float densityDiffusion(Particle particle)
        {
            List<Particle> neighbours = particle.getNeighbours();
            float density = particle.Density();
            float diffDensity = 0f;
            for (int i = 0; i < neighbours.Count; i++)
            {
                Vector2 r = particle.Pos() - neighbours[i].Pos();
                float kernelVal = W(r.Length());
                float dDensity = neighbours[i].Density() - density;
                diffDensity += neighbours[i].Mass() * kernelVal * dDensity;
            }
            return diffDensity * delta * dt;
        }



        public Vector2 XSPH(Particle particle)
        {
            List<Particle> neighbours = particle.getNeighbours();
            Vector2 pos = particle.Pos();
            Vector2 vel = particle.Vel();

            Vector2 correction = Vector2.Zero;
            for (int i = 0; i < neighbours.Count; i++)
            {
                Vector2 R = pos - neighbours[i].Pos();
                float r = R.Length();
                correction += (neighbours[i].Vel() - vel) * W(r);
            }
            return eps * correction;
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
        }


        public void clearCellInfo()
        {
            cellKeys = new (int pIndex, int cellKey)[particles.Length];
            for (int i = 0; i < cellCount; i++) startIndexes[i] = -1;
        }

        #endregion

        #region Objects

        public void addObjects(Preview preview)
        {
            List<PreviewObject> previewObjects = preview.Objects();
            float ratio = displayWidth / (float)preview.Width();
            for (int i = 0; i < previewObjects.Count; i++)
            {
                ObjectType type = previewObjects[i].Type();
                if (type == ObjectType.Circle)
                {
                    PreviewCircle circle = (PreviewCircle)previewObjects[i];
                    SDFCircle objCircle = createCircle(circle, ratio);
                    objects.Add(objCircle);
                }
                else if (type == ObjectType.Box)
                {
                    PreviewBox box = (PreviewBox)previewObjects[i];
                    SDFBox objBox = createBox(box, ratio);
                    objects.Add(objBox);
                }
            }
        }

        public SDFCircle createCircle(PreviewCircle previewObject, float ratio)
        {
            Vector2 pos = previewObject.Pos() * ratio;
            float radius = previewObject.realRadius() * ratio;
            return new SDFCircle(pos, radius);
        }

        public SDFBox createBox(PreviewBox previewObject, float ratio)
        {
            Vector2 pos = previewObject.Pos() * ratio;
            float width = previewObject.realWidth() * ratio;
            float height = previewObject.realHeight() * ratio;
            return new SDFBox(pos, width, height);
        }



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

        #region hsv to rgb

        private void HSVtoRGB(float h, float s, float v, out byte r, out byte g, out byte b)
        {
            float c = v * s;
            float x = c * (1 - (float)Math.Abs((h / 60f) % 2 - 1));
            float m = v - c;

            float r1 = 0, g1 = 0, b1 = 0;

            if (h < 60) { r1 = c; g1 = x; b1 = 0; }
            else if (h < 120) { r1 = x; g1 = c; b1 = 0; }
            else if (h < 180) { r1 = 0; g1 = c; b1 = x; }
            else if (h < 240) { r1 = 0; g1 = x; b1 = c; }
            else if (h < 300) { r1 = x; g1 = 0; b1 = c; }
            else { r1 = c; g1 = 0; b1 = x; }

            r = (byte)(255 * (r1 + m));
            g = (byte)(255 * (g1 + m));
            b = (byte)(255 * (b1 + m));
        }

        #endregion


        #region compute fields

        public void clearBuffers()
        {
            for (int i = 0; i < densityBuffer.Length; i++)
            {
                densityBuffer[i] = 0;
                pressureBuffer[i] = 0;
                pressureWeightBuffer[i] = 0;
                speedBuffer[i] = 0;
                speedWeightBuffer[i] = 0;
            }
        }



        public void computeFields()
        {
            if (displayType == 0) computeDensityField();
            else if (displayType == 1) computePressureField();
            else if (displayType == 2) computeSpeedField();
        }

        public void computeDensityField()
        {
            for (int i = 0; i < particles.Length; i++)
            {
                overlayDensitySplatOnBuffer(particles[i]);
            }
        }

        public void computePressureField()
        {
            for (int i = 0; i < particles.Length; i++)
            {
                overlayPressureSplatOnBuffer(particles[i]);
            }
            for (int i = 0; i < pressureBuffer.Length; i++)
            {
                if (pressureWeightBuffer[i] > 0) pressureBuffer[i] /= pressureWeightBuffer[i];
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
                if (speedWeightBuffer[i] > 0) speedBuffer[i] /= speedWeightBuffer[i];
            }
        }

        #endregion



        #region Bitmap Handling

        public void computeBitmap()
        {
            displayData = displayBitmap.LockBits(
                new Rectangle(0, 0, displayWidth, displayHeight),
                    ImageLockMode.WriteOnly,
                    displayBitmap.PixelFormat);
            
            stride = displayData.Stride;

            if (pixelBuffer == null || pixelBuffer.Length != bufferHeight * stride)
                pixelBuffer = new byte[bufferHeight * stride * pixelsPerSamplePixel];

            displayToPixelBuffer();
            clearBuffers();

            Marshal.Copy(pixelBuffer, 0, displayData.Scan0, pixelBuffer.Length);
            displayBitmap.UnlockBits(displayData);
        }



        public void displayToPixelBuffer()
        {
            if (displayType == 0) densityBufferToPixelBuffer();
            else if (displayType == 1) pressureBufferToPixelBuffer();
            else if (displayType == 2) speedBufferToPixelBuffer();
        }



        public float graphicsKernel(float r_Cells)
        {
            float normalisedDist = r_Cells / gSmoothingRad_Cells;
            if (normalisedDist < 2)
            {
                return (float)Math.Exp(-normalisedDist * normalisedDist);
            }
            else return 0;
        }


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



        #region Density

        public void overlayDensitySplatOnBuffer(Particle particle)
        {
            Vector2 pos = particle.Pos();
            (int cxG, int cyG) = ((int)(pos.X / pixelsPerSamplePixel), (int)(pos.Y / pixelsPerSamplePixel));
            (int sxG, int syG) = (cxG - textureWidth / 2, cyG - textureWidth / 2);

            // prevent out of bounds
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
            float minD = float.MaxValue;
            float maxD = 0;
            float val;
            for (int i = 0; i < densityBuffer.Length; i++)
            {
                val = densityBuffer[i];
                if (val < minD) minD = val;
                if (val > maxD) maxD = val;
            }

            float invRange = 1.0f / (maxD - minD);

            for (int by = 0; by < bufferHeight; by++)
            {
                int row = by * bufferWidth;
                int pyMin = by * pixelsPerSamplePixel;

                for (int bx = 0; bx < bufferWidth; bx++)
                {
                    int pxMin = bx * pixelsPerSamplePixel;

                    float d = densityBuffer[row + bx];

                    float n = d * invRange;
                    n = Math.Min(Math.Max(n, 0f), 1f);

                    n = (float)Math.Sqrt(n);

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

        #region Pressure

        public void overlayPressureSplatOnBuffer(Particle particle)
        {
            Vector2 pos = particle.Pos();
            (int cxG, int cyG) = ((int)(pos.X / pixelsPerSamplePixel), (int)(pos.Y / pixelsPerSamplePixel));
            (int sxG, int syG) = (cxG - textureWidth / 2, cyG - textureWidth / 2);

            int xMin = Math.Max(0, sxG);
            int xMax = Math.Min(bufferWidth, sxG + textureWidth);
            int yMin = Math.Max(0, syG);
            int yMax = Math.Min(bufferHeight, syG + textureWidth);

            float pressure = particle.Pressure();
            for (int y = yMin; y < yMax; y++)
            {
                for (int x = xMin; x < xMax; x++)
                {
                    float weight = splatTexture[(x - sxG) + (y - syG) * textureWidth];
                    pressureBuffer[x + y * bufferWidth] += pressure * weight;
                    pressureWeightBuffer[x + y * bufferWidth] += weight;
                }
            }
        }


        public void pressureBufferToPixelBuffer()
        {
            for (int by = 0; by < bufferHeight; by++)
            {
                int row = by * bufferWidth;
                int pyMin = by * pixelsPerSamplePixel;

                for (int bx = 0; bx < bufferWidth; bx++)
                {
                    int pxMin = bx * pixelsPerSamplePixel;
                    int idx = row + bx;

                    float weight = pressureWeightBuffer[idx];

                    byte r = 0, g = 0, b = 0;

                    if (weight > 0f)
                    {
                        float pressure = pressureBuffer[idx];
                        float n = pressure / maxExpectedPressure;

                        n = Math.Min(Math.Max(0f, n), 1f);

                        n = (float)Math.Sqrt(n);

                        float hue = (1f - n) * 240f;
                        HSVtoRGB(hue, 1f, 1f, out r, out g, out b);
                    }

                    float confidence = (float)Math.Min(weight / pressureWeightThreshold, 1f);

                    // blend colour into background to any remove ugly anomalies
                    r = (byte)(r * confidence + bgR * (1f - confidence));
                    g = (byte)(g * confidence + bgG * (1f - confidence));
                    b = (byte)(b * confidence + bgB * (1f - confidence));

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

        #region Speed

        public void calculateSpeed(Particle particle)
        {
            particle.setSpeed(particle.Vel().Length());
        }


        public void overlaySpeedSplatOnBuffer(Particle particle)
        {
            Vector2 pos = particle.Pos();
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
                    speedWeightBuffer[x + y * bufferWidth] += weight;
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

                    float weight = speedWeightBuffer[idx];

                    byte r = 0, g = 0, b = 0;

                    if (weight > 0f)
                    {
                        float speed = speedBuffer[idx];
                        float n = speed / maxExpectedSpeed;

                        n = Math.Min(Math.Max(0f, n), 1f);

                        n = (float)Math.Sqrt(n);

                        float hue = (1f - n) * 240f;
                        HSVtoRGB(hue, 1f, 1f, out r, out g, out b);
                    }

                    float confidence = (float)Math.Min(weight / speedWeightThreshold, 1f);

                    r = (byte)(r * confidence + bgR * (1f - confidence));
                    g = (byte)(g * confidence + bgG * (1f - confidence));
                    b = (byte)(b * confidence + bgB * (1f - confidence));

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

        #endregion



        #region Display

        private void displaySimulation(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            e.Graphics.Clear(this.BackColor);

            e.Graphics.DrawImage(displayBitmap, 0, 0);

            drawObjects(sender, e);
            drawParticlesAndInfluence(sender, e);

            drawSampler(sender, e);
        }


        public void drawObjects(object sender, PaintEventArgs e)
        {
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
        }


        public void drawParticlesAndInfluence(object sender, PaintEventArgs e)
        {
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
        }


        public void drawSampler(object sender, PaintEventArgs e)
        {
            if (sampling)
            {
                e.Graphics.DrawEllipse(Pens.Red, samplerPos.X - 5, samplerPos.Y - 5, 10, 10);
            }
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
        


        private void rb_DisplayDensity_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_DisplayDensity.Checked) displayType = 0;
        }
        private void rb_DisplayPressure_CheckedChanged(object sender, EventArgs e)
        {
            if(rb_DisplayPressure.Checked) displayType = 1;
        }
        private void rb_DisplaySpeed_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_DisplaySpeed.Checked) displayType = 2;
        }



        private void Simulation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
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
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        #endregion



        #region Mouse Interactions

        private void Simulation_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                clicking = true;
                mousePos = new Vector2(e.Location.X, e.Location.Y);
            }
            else if (e.Button == MouseButtons.Right)
            {
                sampling = true;
                cb_SamplerEnabled.Checked = true;
                updateSamplerPos(e.Location.X, e.Location.Y);
            }
        }


        private void Simulation_MouseUp(object sender, MouseEventArgs e)
        {
            // remove interaction at mouse pos
            if (e.Button == MouseButtons.Left)
            {
                clicking = false;
            }
        }


        private void Simulation_MouseMove(object sender, MouseEventArgs e)
        {
            // if mouse down, move interaction to new mouse pos
            if (clicking)
            {
                mousePos = new Vector2(e.Location.X, e.Location.Y);
            }
        }

        #endregion



        #region Sampler

        public void sampler()
        {
            if (sampling == true)
            {
                float sample = getDisplayValue();

                // scale density so number looks decent
                if (sampleType < 1) sample *= 100000;

                displaySample(sample);
            }
        }


        public float getDisplayValue()
        {
            List<Particle> neighbours = getNeighbours(samplerPos);
            float value = 0;
            for (int i = 0; i < neighbours.Count; i++)
            {
                Particle particle = neighbours[i];
                float dist = Vector2.Distance(particle.Pos(), samplerPos);
                float influence = W(dist);
                if (sampleType < 1) value += particle.Density() * influence;
                else if (sampleType < 2) value += particle.Pressure() * influence;
                else if (sampleType < 3) value += particle.Speed() * influence;
            }
            return value;
        }


        public void displaySample(float sample)
        {
            string sampleString = sample.ToString();
            if (sampleType < 1) txb_DensitySampler.Text = sampleString;
            else if (sampleType < 2) txb_PressureSampler.Text = sampleString;
            else if (sampleType < 3) txb_SpeedSampler.Text = sampleString;
        }


        public void updateSamplerPos(float x, float y)
        {
            samplerPos = new Vector2(x, y);
        }


        private void rb_DensitySampler_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_DensitySampler.Checked) sampleType = 0;
            clearSampleReadings();
        }

        private void rb_PressureSampler_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_PressureSampler.Checked) sampleType = 1;
            clearSampleReadings();
        }

        private void rb_SpeedSampler_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_SpeedSampler.Checked) sampleType = 2;
            clearSampleReadings();
        }


        public void clearSampleReadings()
        {
            txb_DensitySampler.Text = "";
            txb_PressureSampler.Text = "";
            txb_SpeedSampler.Text = "";
        }


        private void cb_SamplerEnabled_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_SamplerEnabled.Checked) sampling = true;
            else
            {
                clearSampleReadings();
                sampling = false;
            }
        }

        #endregion

        #region Debug

        // WARNING - a Debug.WriteLine used inside a parallel loop causes MASSIVE performance drops
        public void hashUsedCheck()
        {
            int occupied = 0;
            for (int i = 0; i < startIndexes.Length; i++)
                if (startIndexes[i] != -1) occupied++;

            Debug.WriteLine($"Occupied hash buckets: {occupied}");
        }


        public void freezeSimulation(int i)
        {
            if (i == 100)
            {
                SimulationClock.Enabled = false;
            }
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


        private void Simulation_FormClosing(object sender, FormClosingEventArgs e)
        {
            mainMenu.Show();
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


        public void onlyShowFirstFrame()
        {
            SimulationClock.Enabled = false;
        }


        public void objectParameterCheck(Preview preview)
        {
            // this method will only work with one box inputted to the simulation as it is just to test the conversion
            PreviewBox box = (PreviewBox)preview.Objects()[0];
            float width = box.Width();
            float height = box.Height();
            Vector2 pos = box.Pos();

            SDFBox boxR = (SDFBox)objects[0];
            float widthR = boxR.getWidth();
            float heightR = boxR.getHeight();
            Vector2 posR = boxR.getCentre();

            MessageBox.Show($"Preview -\nWidth: {width}\nHeight: {height}\nPos: {pos}\n" +
                $"\nSim -\nWidth: {widthR}\nHeight: {heightR}\nPos: {posR}\n" +
                $"\nRatio: {displayWidth / (float)preview.Width()}");
        }


        public void parameterInputCheck()
        {
            // any calculations here are simply to reverse anything done in the constructor to get original values
            // with the exception of resolution as i did not have access to Math.Log2()
            MessageBox.Show(
                $"Particle mass: {particleMass}\nGravity: {g}\nSpeed of Sound: {SOS}" +
                $"\nRest density: {restDensity}\nViscosity Multiplier: {viscosityMultiplier}" +
                $"\nSmoothing radius: {smoothingRadius}\nRefresh Rate: {1 / dt}" +
                $"\nWind Speed: {windSpeed}\n" +
                $"\nParticle Count: {particleCount}\nG Smoothing Radius: {gSmoothingRad_Cells * pixelsPerSamplePixel}" +
                $"\nG Refresh Rate: {1000 / GraphicsClock.Interval}\nResolution: {pixelsPerSamplePixel}");
        }

        #endregion
    }
}