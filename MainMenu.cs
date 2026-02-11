using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace Fluid_Sim_0._5
{
    public partial class MainMenu : Form
    {
        private Preview preview;
        private Simulation simulation;

        private SimulationMode simMode = SimulationMode.FreePlay;
        private SimulationSettings settings = new SimulationSettings();

        private GraphicsSettings gSettings = new GraphicsSettings();

        private bool manualEdit = true;

        private bool updatingGUI = false;



        private float particleMassScale;
        private float gravityScale;
        private float SOSScale;
        private float restDensityScale;
        private float viscosityMultiplierScale;
        private float smoothingRadiusScale;
        private float simulationRefreshRateScale;
        private float windSpeedScale;

        private float graphicsSmoothingRadiusScale;
        private float graphicsRefreshRateScale;



        public MainMenu()
        {
            InitializeComponent();

            setToolTips();
            assignScales();

            preview = new Preview(pnl_SimulationPreview.Width, pnl_SimulationPreview.Height);
            pnl_SimulationPreview.Paint += new PaintEventHandler(pnl_SimulationPreview_Paint);
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true);
        }



        #region initialise
        private void setToolTips()
        {
            tt_ParticleMass.SetToolTip(txb_ParticleMass,
                "Mass of the particles\nRecommend auto for best results");
            tt_Gravity.SetToolTip(txb_Gravity,
                "Strength of gravity in the sim");
            tt_SOS.SetToolTip(txb_SOS,
                "This controls the strength of the pressure\nforce between particles");
            tt_RestDensity.SetToolTip(txb_RestDensity,
                "How close particles are to each other\nwhen at rest");
            tt_ViscosityMultiplier.SetToolTip(txb_ViscosityMultiplier,
                "Controls the strength of viscosity");
            tt_SmoothingRadius.SetToolTip(txb_SmoothingRadius,
                "The max distance one particle\ncan affect another");
            tt_SimRefreshRate.SetToolTip(txb_SimRefreshRate,
                "Timestep of the simulation,\nsmaller = more accurate");
            tt_WindSpeed.SetToolTip(txb_WindSpeed,
                "Controls the wind speed in wind tunnel mode.\nNo wind in free play mode");

            tt_GraphicsSmoothingRadius.SetToolTip(txb_GraphicsSmoothingRadius,
                "The radius of influence a particle\nhas on the display");
            tt_GraphicsRefreshRate.SetToolTip(txb_GraphicsRefreshRate,
                "How many frames displayed per second");
            tt_GraphicsResolution.SetToolTip(txb_GraphicsResolution,
                "Controls display resolution\n!!High res very taxing!!");
            tt_ParticleCount.SetToolTip(txb_ParticleCount,
                "Number of particles in sim\nRecommended 1-3k");

            tt_FreePlay.SetToolTip(btn_FreePlayPreset,
                "In this mode you can use your mouse to\ninteract with the fluid");
            tt_WindTunnel.SetToolTip(btn_WindTunnelPreset,
                "In this mode, fluid flows from the left\nto the right at the speed you set");

            tt_StartSim.SetToolTip(StartSim_btn,
                "In the sim you can left click anywhere on the fluid to interact.\n" +
                "You can also right click to enable the sampler and update\n" +
                "its current position to your mouse");
        }
        
        private void assignScales()
        {
            // scales are used to convert trackbar input to data suitable for the sim
            particleMassScale = 100f;
            gravityScale = 10f;
            SOSScale = 2f;
            restDensityScale = 1000f;
            viscosityMultiplierScale = 250f;
            smoothingRadiusScale = 10f;
            simulationRefreshRateScale = 4f;
            windSpeedScale = 4f;

            graphicsSmoothingRadiusScale = 10f;
            graphicsRefreshRateScale = 4f;
        }
        #endregion


        #region start

        private void StartSim_btn_Click(object sender, EventArgs e)
        {
            checkWindSpeed();

            (bool nullDetected, string error) = checkParameters();
            if (nullDetected)
            {
                MessageBox.Show(error);
                return;
            }

            if (manualEdit) manualSettings();
            
            simulation = new Simulation(this, settings, gSettings, preview);
            simulation.Show();
            this.Hide();
        }



        public (bool, string) checkParameters()
        {
            bool nullDetected = false;
            string errorMessage = "";


            float mass = settings.particleMass;
            if (mass < 0 || mass == float.NaN)
            {
                nullDetected = true;
                errorMessage += " Mass not configured.\n";
            }

            float g = settings.gravity;
            if (g < 0 || g == float.NaN)
            {
                nullDetected = true;
                errorMessage += " Gravity not configured.\n";
            }

            float SOS = settings.SOS;
            if (SOS < 0 || SOS == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Speed of sound not configured.\n";
            }

            float rd = settings.restDensity;
            if (rd < 0  || rd == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Rest density not configured.\n";
            }

            float vm = settings.viscosityMultiplier;
            if (vm < 0 || vm == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Viscosity multiplier not configured.\n";
            }

            float sr = settings.smoothingRadius;
            if (sr < 0 || sr == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Smoothing radius not configured.\n";
            }

            float rr = settings.refreshRate;
            if (rr <= 0 || rr == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Refresh rate not configured.\n";
            }

            SimulationMode mode = settings.Mode;
            if (mode == SimulationMode.WindTunnel || mode == SimulationMode.FreePlay) 
            {
                float ws = settings.windSpeed;
                if (settings.Mode == SimulationMode.WindTunnel)
                {
                    if (ws < 0 || ws == float.NaN)
                    {
                        nullDetected = true;
                        errorMessage += " Wind speed not configured.\n";
                    }
                }
            }
            else
            {
                nullDetected = true;
                errorMessage += " Simulation mode not configured.\n";
            }

            float gsr = gSettings.smoothingRadius;
            if (gsr < 0 || gsr == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Graphics smoothing radius not configured.\n";
            }

            float grr = gSettings.refreshRate;
            if (grr <= 0 || grr == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Graphics refresh rate not configured.\n";
            }

            int grl = gSettings.resolution;
            if (grl < 0 || grl == float.NaN) 
            {
                nullDetected = true;
                errorMessage += " Resolution not configured.\n";
            }

            return (nullDetected, errorMessage);
        }



        public void checkWindSpeed()
        {
            if (settings.Mode == SimulationMode.WindTunnel)
            {
                settings.windSpeed = tkb_WindSpeed.Value / windSpeedScale;
            }
        }



        public void manualSettings()
        {
            string particleCountS = txbR_ParticleCount.Text;
            if (int.TryParse(particleCountS, NumberStyles.Float, CultureInfo.InvariantCulture, out int parsed))
            {
                gSettings.particleCount = parsed;
            }
            else
            {
                return;
            }
            if (cb_AutoParticleMass.Checked)
            {
                settings.particleMass = settings.restDensity * 450f;
            }
            else
            {
                settings.particleMass = float.Parse(txbR_ParticleMass.Text, CultureInfo.InvariantCulture);
            } 
        }

        #endregion



        #region GUI

        #region Preview Panel

        private void pnl_SimulationPreview_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(preview.Bitmap(), 0, 0);
        }


        #region mice interactions

        private void pnl_SimulationPreview_MouseDown(object sender, MouseEventArgs e)
        {
            //Debug.WriteLine("Mouse Down");
            Vector2 pos = new Vector2(e.Location.X, e.Location.Y);
            preview.mouseDown(pos);
            pnl_SimulationPreview.Refresh();

            objectTrackBars();
        }

        public void objectTrackBars()
        {
            if (preview.objectSelected())
            {
                updatePreviewTrackBars();
            }
        }

        public void updatePreviewTrackBars()
        {
            PreviewObject currentObject = preview.getCurrentObject();
            ObjectType type = currentObject.Type();
            if (type == ObjectType.Box)
            {
                PreviewBox box = (PreviewBox)currentObject;
                float width = box.Width();
                float height = box.Height();
                float scale = box.Scale();
                appendObjectTrackBarValues(scale, 0, width, height);
            }
            else if (type == ObjectType.Circle)
            {
                PreviewCircle circle = (PreviewCircle)currentObject;
                float radius = circle.Radius();
                float scale = circle.Scale();
                appendObjectTrackBarValues(scale, radius, 0, 0);
            }
        }

        public void appendObjectTrackBarValues(float scale, float radius, float width, float height)
        {
            tkb_ObjectScale.Value = (int)(scale * 100f);
            tkb_CircleRadius.Value = (int)radius;
            tkb_BoxWidth.Value = (int)width;
            tkb_BoxHeight.Value = (int)height;
        }



        private void pnl_SimulationPreview_MouseMove(object sender, MouseEventArgs e)
        {
            if (!preview.IsDragging()) return;
            Vector2 pos = new Vector2(e.Location.X, e.Location.Y);
            preview.mouseMove(pos);
            pnl_SimulationPreview.Refresh();
        }



        private void pnl_SimulationPreview_MouseUp(object sender, MouseEventArgs e)
        {
            //Debug.WriteLine("Mouse Up");
            preview.mouseUp();
            pnl_SimulationPreview.Refresh();
        }

        #endregion



        #region object controls

        private void btn_AddBox_Click(object sender, EventArgs e)
        {
            preview.addBox();
            pnl_SimulationPreview.Refresh();
            objectTrackBars();
        }

        private void btn_AddCircle_Click(object sender, EventArgs e)
        {
            preview.addCircle();
            pnl_SimulationPreview.Refresh();
            objectTrackBars();
        }

        private void btn_DeleteObject_Click(object sender, EventArgs e)
        {
            preview.deleteObject();
            pnl_SimulationPreview.Refresh();
            appendObjectTrackBarValues(1, 0, 0, 0);
        }


        private void tkb_ObjectScale_Scroll(object sender, EventArgs e)
        {
            int value = tkb_ObjectScale.Value;
            float scale = (float)(value / 100f);
            preview.scaleObject(scale);
            pnl_SimulationPreview.Refresh();
        }


        private void tkb_CircleRadius_Scroll(object sender, EventArgs e)
        {
            int value = tkb_CircleRadius.Value;
            preview.circleRadiusScroll(value);
            pnl_SimulationPreview.Refresh();
        }
        private void tkb_BoxWidth_Scroll(object sender, EventArgs e)
        {
            int value = tkb_BoxWidth.Value;
            preview.boxWidthScroll(value);
            pnl_SimulationPreview.Refresh();
        }
        private void tkb_BoxHeight_Scroll(object sender, EventArgs e)
        {
            int value = tkb_BoxHeight.Value;
            preview.boxHeightScroll(value);
            pnl_SimulationPreview.Refresh();
        }

        #endregion

        #endregion

        #region tkb-txb conversion

        public float tkbToTxb(int input, TrackBar tkb, TextBox txbR, float scale)
        {
            updatingGUI = true;
            float value = input / scale;
            txbR.Text = value.ToString();
            updatingGUI = false;
            return value;
        }



        public float txbToTrackBar(string input, TrackBar tkb, float scale)
        {
            updatingGUI = true;

            if (float.TryParse(input, NumberStyles.Float,
                               CultureInfo.InvariantCulture, out float parsed))
            {
                int trackValue = (int)(parsed * scale);

                tkb.Value = Math.Min(Math.Max(trackValue, tkb.Minimum), tkb.Maximum);

                updatingGUI = false;
                return parsed; 
            }

            updatingGUI = false;
            return parsed;
        }

        #endregion

        #region setting inputs

        #region Particle Mass

        private void tkb_ParticleMass_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.particleMass = tkbToTxb(tkb_ParticleMass.Value, tkb_ParticleMass, txbR_ParticleMass, particleMassScale);
        }

        private void txbR_ParticleMass_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.particleMass = txbToTrackBar(txbR_ParticleMass.Text, tkb_ParticleMass, particleMassScale);
        }

        private void txbR_ParticleMass_Enter(object sender, EventArgs e)
        {
            txb_ParticleMass.ForeColor = Color.Black;
            tkb_ParticleMass.Enabled = true;
            txbR_ParticleMass.BackColor = Color.White;
            cb_AutoParticleMass.Checked = false;
        }



        private void cb_AutoParticleMass_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_AutoParticleMass.Checked)
            {
                txb_ParticleMass.ForeColor = Color.Gray;
                tkb_ParticleMass.Enabled = false;
                txbR_ParticleMass.Enabled = false;

            }
            else
            {
                txb_ParticleMass.ForeColor = Color.Black;
                tkb_ParticleMass.Enabled = true;
                txbR_ParticleMass.Enabled = true;
            }
        }

        #endregion
        #region Gravity

        private void tkb_Gravity_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.gravity = tkbToTxb(tkb_Gravity.Value, tkb_Gravity, txbR_Gravity, gravityScale);
        }

        private void txbR_Gravity_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.gravity = txbToTrackBar(txbR_Gravity.Text, tkb_Gravity, gravityScale);
        }

        #endregion
        #region Speed of Sound

        private void tkb_SOS_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.SOS = tkbToTxb(tkb_SOS.Value, tkb_SOS, txbR_SOS, SOSScale);
        }

        private void txbR_SOS_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.SOS = txbToTrackBar(txbR_SOS.Text, tkb_SOS, SOSScale);
        }

        #endregion
        #region Rest Density

        private void tkb_RestDensity_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.restDensity = tkbToTxb(tkb_RestDensity.Value, tkb_RestDensity, txbR_RestDensity, restDensityScale);
        }

        private void txbR_RestDensity_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.restDensity = txbToTrackBar(txbR_RestDensity.Text, tkb_RestDensity, restDensityScale);
        }

        #endregion
        #region Viscosity Multiplier

        private void tkb_ViscosityMultiplier_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.viscosityMultiplier = tkbToTxb(tkb_ViscosityMultiplier.Value, tkb_ViscosityMultiplier, txbR_ViscosityMultiplier, viscosityMultiplierScale);
        }

        private void txbR_ViscosityMultiplier_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.viscosityMultiplier = txbToTrackBar(txbR_ViscosityMultiplier.Text, tkb_ViscosityMultiplier, viscosityMultiplierScale);
        }

        #endregion
        #region smoothing radius

        private void tkb_SmoothingRadius_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.smoothingRadius = tkbToTxb(tkb_SmoothingRadius.Value, tkb_SmoothingRadius, txbR_SmoothingRadius, smoothingRadiusScale);
        }

        private void txbR_SmoothingRadius_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.smoothingRadius = txbToTrackBar(txbR_SmoothingRadius.Text, tkb_SmoothingRadius, smoothingRadiusScale);
        }

        #endregion
        #region Simulation Refresh Rate

        private void tkb_SimRefreshRate_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.refreshRate = tkbToTxb(tkb_SimRefreshRate.Value, tkb_SimRefreshRate, txbR_SimRefreshRate, simulationRefreshRateScale);
        }

        private void txbR_SimRefreshRate_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.refreshRate = txbToTrackBar(txbR_SimRefreshRate.Text, tkb_SimRefreshRate, simulationRefreshRateScale);
        }

        #endregion
        #region Wind Speed

        private void tkb_WindSpeed_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.windSpeed = tkbToTxb(tkb_WindSpeed.Value, tkb_WindSpeed, txbR_WindSpeed, windSpeedScale);
        }

        private void txbR_WindSpeed_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            settings.windSpeed = txbToTrackBar(txbR_WindSpeed.Text, tkb_WindSpeed, windSpeedScale);
        }

        #endregion


        #region Graphics Smoothing Radius

        private void tkb_GraphicsSmoothingRadius_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            gSettings.smoothingRadius = tkbToTxb(tkb_GraphicsSmoothingRadius.Value, tkb_GraphicsSmoothingRadius, txbR_GraphicsSmoothingRadius, graphicsSmoothingRadiusScale);
        }

        private void txbR_GraphicsSmoothingRadius_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            gSettings.smoothingRadius = txbToTrackBar(txbR_GraphicsSmoothingRadius.Text, tkb_GraphicsSmoothingRadius, graphicsSmoothingRadiusScale);
        }

        #endregion
        #region Graphics Refresh Rate

        private void tkb_GraphicsRefreshRate_Scroll(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            gSettings.refreshRate = tkbToTxb(tkb_GraphicsRefreshRate.Value, tkb_GraphicsRefreshRate, txbR_GraphicsRefreshRate, graphicsRefreshRateScale);
        }

        private void txbR_GraphicsRefreshRate_TextChanged(object sender, EventArgs e)
        {
            if (updatingGUI) return;
            gSettings.refreshRate = txbToTrackBar(txbR_GraphicsRefreshRate.Text, tkb_GraphicsRefreshRate, graphicsRefreshRateScale);
        }

        #endregion
        #region Graphics Resolution

        private void tkb_GraphicsResolution_Scroll(object sender, EventArgs e)
        {
            int value = tkb_GraphicsResolution.Value;
            txbR_GraphicsResolution.Text = value.ToString();
            gSettings.resolution = value;
        }

        private void txbR_GraphicsResolution_TextChanged(object sender, EventArgs e)
        {
            string input = tkb_GraphicsResolution.Text;
            if (int.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out int parsed))
            {
                gSettings.resolution = parsed;
                tkb_GraphicsResolution.Value = parsed;
            }
        }

        #endregion


        #region Sim Mode

        private void rb_WindTunnel_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_WindTunnel.Checked) settings.Mode = SimulationMode.WindTunnel;
        }

        private void rb_FreePlay_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_FreePlay.Checked) settings.Mode = SimulationMode.FreePlay;
        }

        #endregion

        #endregion

        #endregion



        #region Simulation Button Clicks

        private void btn_WindTunnelPreset_Click(object sender, EventArgs e)
        {
            simMode = SimulationMode.WindTunnel;
            presetClick();
            btn_WindTunnelPreset.BackColor = Color.LightBlue;
            btn_FreePlayPreset.BackColor = Color.White;
            btn_EditSettings.BackColor = Color.White;
            lockStartingPosition();
        }

        private void btn_FreePlayPreset_Click(object sender, EventArgs e)
        {
            simMode = SimulationMode.FreePlay;
            presetClick();
            btn_FreePlayPreset.BackColor = Color.LightBlue;
            btn_WindTunnelPreset.BackColor = Color.White;
            btn_EditSettings.BackColor = Color.White;
            unlockStartingPosition();
        }



        public void presetClick()
        {
            loadSimPreset();
            updateSettingstxbR();
            lockSettingstxbR();
        }

        private void loadSimPreset()
        {
            if (simMode == SimulationMode.FreePlay) 
                settings = SimulationPresets.FreePlay();

            else if (simMode == SimulationMode.WindTunnel) 
                settings = SimulationPresets.WindTunnel();

            setTrackBars();
            disableManualSettings();
        }

        public void setTrackBars()
        {
            tkb_Gravity.Value = (int)(settings.gravity * gravityScale);
            tkb_SOS.Value = (int)(settings.SOS * SOSScale);
            tkb_RestDensity.Value = (int)(settings.restDensity * restDensityScale);
            tkb_ViscosityMultiplier.Value = (int)(settings.viscosityMultiplier * viscosityMultiplierScale);
            tkb_SmoothingRadius.Value = (int)(settings.smoothingRadius * smoothingRadiusScale);
        }



        private void btn_EditSettings_Click(object sender, EventArgs e)
        {
            enableManualSettings();
        }



        private void rb_Random_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_Random.Checked) settings.StartingPosition = StartingPosition.Random;
        }

        private void rb_Left_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_Left.Checked) settings.StartingPosition = StartingPosition.Left;
        }

        private void rb_Top_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_Top.Checked) settings.StartingPosition = StartingPosition.Top;
        }

        private void rb_Square_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_Square.Checked) settings.StartingPosition = StartingPosition.Square;
        }

        #endregion

        #region setting changes handling

        public void enableManualSettings()
        {
            whiteSettings();
            manualEdit = true;
            btn_EditSettings.BackColor = Color.LightBlue;
            btn_WindTunnelPreset.BackColor = Color.White;
            btn_FreePlayPreset.BackColor = Color.White;
            unlockSettingsTrackbars();
            unlockAutoMass();
            unlockSimModeSelection();
            unlockSettingstxbR();
            unlockStartingPosition();
        }


        public void disableManualSettings()
        {
            graySettings();
            manualEdit = false;
            lockSettingsTrackbars();
            lockAutoMass();
            lockSimModeSelection();
        }



        public void updateSettingstxbR()
        {
            txbR_ParticleMass.Text = settings.particleMass.ToString();
            txbR_Gravity.Text = settings.gravity.ToString();
            txbR_SOS.Text = settings.SOS.ToString();
            txbR_RestDensity.Text = settings.restDensity.ToString();
            txbR_ViscosityMultiplier.Text = settings.viscosityMultiplier.ToString();
            txbR_SmoothingRadius.Text = settings.smoothingRadius.ToString();
            txbR_SimRefreshRate.Text = settings.refreshRate.ToString();
        }

        public void updateGraphicstxbR()
        {
            txbR_GraphicsSmoothingRadius.Text = gSettings.smoothingRadius.ToString();
            txbR_GraphicsRefreshRate.Text = gSettings.refreshRate.ToString();
            txbR_GraphicsResolution.Text = gSettings.resolution.ToString();
            txbR_ParticleCount.Text = gSettings.particleCount.ToString();
        }

        #endregion

        #region Settings GUI Editing

        public void whiteSettings()
        {
            #region txb
            txb_ParticleMass.ForeColor = SystemColors.WindowText;
            txb_Gravity.ForeColor = SystemColors.WindowText;
            txb_SOS.ForeColor = SystemColors.WindowText;
            txb_RestDensity.ForeColor = SystemColors.WindowText;
            txb_ViscosityMultiplier.ForeColor = SystemColors.WindowText;
            txb_SmoothingRadius.ForeColor = SystemColors.WindowText;
            txb_SimRefreshRate.ForeColor = SystemColors.WindowText;
            #endregion
            #region tkb
            tkb_ParticleMass.BackColor = SystemColors.Menu;
            tkb_Gravity.BackColor = SystemColors.Menu;
            tkb_SOS.BackColor = SystemColors.Menu;
            tkb_RestDensity.BackColor = SystemColors.Menu;
            tkb_ViscosityMultiplier.BackColor = SystemColors.Menu;
            tkb_SmoothingRadius.BackColor = SystemColors.Menu;
            tkb_SimRefreshRate.BackColor = SystemColors.Menu;
            #endregion

            btn_WindTunnelPreset.BackColor = Color.White;
            btn_FreePlayPreset.BackColor = Color.White;
        }


        public void graySettings()
        {
            txb_ParticleMass.ForeColor = SystemColors.WindowFrame;
            txb_Gravity.ForeColor = SystemColors.WindowFrame;
            txb_SOS.ForeColor = SystemColors.WindowFrame;
            txb_RestDensity.ForeColor = SystemColors.WindowFrame;
            txb_ViscosityMultiplier.ForeColor = SystemColors.WindowFrame;
            txb_SmoothingRadius.ForeColor = SystemColors.WindowFrame;
            txb_SimRefreshRate.ForeColor = SystemColors.WindowFrame;
        }


        #region locks

        public void lockSimModeSelection()
        {
            rb_FreePlay.Enabled = false;
            rb_WindTunnel.Enabled = false;
        }

        public void unlockSimModeSelection()
        {
            rb_FreePlay.Enabled = true;
            rb_WindTunnel.Enabled = true;
        }



        public void lockSettingsTrackbars()
        {
            tkb_ParticleMass.Enabled = false;
            tkb_Gravity.Enabled = false;
            tkb_SOS.Enabled = false;
            tkb_RestDensity.Enabled = false;
            tkb_ViscosityMultiplier.Enabled = false;
            tkb_SmoothingRadius.Enabled = false;
            tkb_SimRefreshRate.Enabled = false;
        }

        public void unlockSettingsTrackbars()
        {
            tkb_ParticleMass.Enabled = true;
            tkb_Gravity.Enabled = true;
            tkb_SOS.Enabled = true;
            tkb_RestDensity.Enabled = true;
            tkb_ViscosityMultiplier.Enabled = true;
            tkb_SmoothingRadius.Enabled = true;
            tkb_SimRefreshRate.Enabled = true;
        }



        public void lockAutoMass()
        {
            cb_AutoParticleMass.Enabled = false;
            cb_AutoParticleMass.ForeColor = SystemColors.WindowFrame;
        }

        public void unlockAutoMass()
        {
            cb_AutoParticleMass.Enabled = true;
            cb_AutoParticleMass.ForeColor = SystemColors.WindowText;
        }



        public void lockSettingstxbR()
        {
            txbR_ParticleMass.Enabled = false;
            txbR_Gravity.Enabled = false;
            txbR_SOS.Enabled = false;
            txbR_RestDensity.Enabled = false;
            txbR_ViscosityMultiplier.Enabled = false;
            txbR_SmoothingRadius.Enabled = false;
            txbR_SimRefreshRate.Enabled = false;
        }

        public void unlockSettingstxbR()
        {
            txbR_ParticleMass.Enabled = true;
            txbR_Gravity.Enabled = true;
            txbR_SOS.Enabled = true;
            txbR_RestDensity.Enabled = true;
            txbR_ViscosityMultiplier.Enabled = true;
            txbR_SmoothingRadius.Enabled = true;
            txbR_SimRefreshRate.Enabled = true;
        }



        public void lockStartingPosition()
        {
            rb_Random.Checked = true;

            rb_Random.Enabled = false;
            rb_Left.Enabled = false;
            rb_Top.Enabled = false;
            rb_Square.Enabled = false;
        }

        public void unlockStartingPosition()
        {
            rb_Random.Enabled = true;
            rb_Left.Enabled = true;
            rb_Top.Enabled = true;
            rb_Square.Enabled = true;
        }

        #endregion

        #endregion



        #region Graphics Button Click

        private void btn_LowGraphics_Click(object sender, EventArgs e)
        {
            graphicsPreset(1);
            btn_LowGraphics.BackColor = Color.LightBlue;
            btn_MediumGraphics.BackColor = Color.White;
            btn_HighGraphics.BackColor = Color.White;
        }

        private void btn_MediumGraphics_Click(object sender, EventArgs e)
        {
            graphicsPreset(2);
            btn_LowGraphics.BackColor = Color.White;
            btn_MediumGraphics.BackColor = Color.LightBlue;
            btn_HighGraphics.BackColor = Color.White;
        }

        private void btn_HighGraphics_Click(object sender, EventArgs e)
        {
            graphicsPreset(3);
            btn_LowGraphics.BackColor = Color.White;
            btn_MediumGraphics.BackColor = Color.White;
            btn_HighGraphics.BackColor = Color.LightBlue;
        }



        public void graphicsPreset(int preset)
        {
            btn_CustomGraphics.BackColor = Color.White;
            loadGraphicsPreset(preset);
            updateGraphicstxbR();
        }

        public void loadGraphicsPreset(int preset)
        {
            if (preset == 3)
            {
                gSettings = GraphicsPresets.high();
            }
            else if (preset == 2)
            {
                gSettings = GraphicsPresets.medium();
            }
            else if (preset == 1)
            {
                gSettings = GraphicsPresets.low();
            }
            updateGraphicstxbR();
            disableManualGraphicsSettings();
            setGraphicsTrackbars();
            lockGraphicstxbR();
        }



        public void disableManualGraphicsSettings()
        {
            grayGraphicsSettings();
            lockGraphicsTrackbars();
            txbR_ParticleCount.Enabled = false;
        }

        private void btn_CustomGraphics_Click(object sender, EventArgs e)
        {
            whiteGraphicsSettings();
            unlockGraphicsTrackbars();
            unlockGraphicstxbR();
            txbR_ParticleCount.Enabled = true;
            btn_CustomGraphics.BackColor = Color.LightBlue;
            btn_LowGraphics.BackColor = Color.White;
            btn_MediumGraphics.BackColor = Color.White;
            btn_HighGraphics.BackColor = Color.White;
        }

        #endregion

        #region Graphics GUI Editing

        public void setGraphicsTrackbars()
        {
            tkb_GraphicsSmoothingRadius.Value = (int)(gSettings.smoothingRadius * graphicsSmoothingRadiusScale);
            tkb_GraphicsRefreshRate.Value = (int)(gSettings.refreshRate * graphicsRefreshRateScale);
            tkb_GraphicsResolution.Value = gSettings.resolution;
        }


        public void grayGraphicsSettings()
        {
            txb_GraphicsSmoothingRadius.ForeColor = SystemColors.WindowFrame;
            txb_GraphicsRefreshRate.ForeColor = SystemColors.WindowFrame;
            txb_GraphicsResolution.ForeColor = SystemColors.WindowFrame;
            txb_ParticleCount.ForeColor = SystemColors.WindowFrame;
        }


        public void whiteGraphicsSettings()
        {
            #region txb
            txb_GraphicsSmoothingRadius.ForeColor = SystemColors.WindowText;
            txb_GraphicsRefreshRate.ForeColor = SystemColors.WindowText;
            txb_GraphicsResolution.ForeColor = SystemColors.WindowText;
            txb_ParticleCount.ForeColor = SystemColors.WindowText;
            #endregion
            #region txbR
            txbR_GraphicsSmoothingRadius.BackColor = Color.White;
            txbR_GraphicsRefreshRate.BackColor = Color.White;
            txbR_GraphicsResolution.BackColor = Color.White;
            txbR_ParticleCount.BackColor = Color.White;
            #endregion
        }


        #region locks

        public void lockGraphicstxbR()
        {
            txbR_GraphicsSmoothingRadius.Enabled = false;
            txbR_GraphicsRefreshRate.Enabled = false;
            txbR_GraphicsResolution.Enabled = false;
        }

        public void unlockGraphicstxbR()
        {
            txbR_GraphicsSmoothingRadius.Enabled = true;
            txbR_GraphicsRefreshRate.Enabled = true;
            txbR_GraphicsResolution.Enabled = true;
        }


        public void lockGraphicsTrackbars()
        {
            tkb_GraphicsSmoothingRadius.Enabled = false;
            tkb_GraphicsRefreshRate.Enabled = false;
            tkb_GraphicsResolution.Enabled = false;
        }

        public void unlockGraphicsTrackbars()
        {
            tkb_GraphicsRefreshRate.Enabled = true;
            tkb_GraphicsSmoothingRadius.Enabled = true;
            tkb_GraphicsResolution.Enabled = true;
        }

        #endregion

        #endregion
    }
}
