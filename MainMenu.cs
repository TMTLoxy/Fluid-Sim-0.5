using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace Fluid_Sim_0._5
{
    public partial class MainMenu : Form
    {
        private SimulationMode simMode = SimulationMode.FreePlay;
        private SimulationSettings settings = new SimulationSettings();
        private GraphicsSettings gSettings = new GraphicsSettings();
        private bool manualEdit = true;

        private bool updatingGUI = false;

        private float idealParticleDistance = 1.5f;
        public MainMenu()
        {
            InitializeComponent();
            #region Tooltips
            tt_ParticleCount.SetToolTip(txb_ParticleCount,
                "Number of particles in sim\nRecommended 1-3k");

            #endregion
        }

        private void StartSim_btn_Click(object sender, EventArgs e)
        {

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
                MessageBox.Show("Wrong Particle Count");
                return;
            }
            if (cb_AutoParticleMass.Checked)
            {
                settings.particleMass = settings.restDensity * idealParticleDistance * idealParticleDistance;
            }
            else settings.particleMass = float.Parse(txbR_ParticleMass.Text, CultureInfo.InvariantCulture); 
        }

        //Simulation SimulationWindow = new Simulation(
        //        this,
        //        graphicsFrameInterval, graphicsSmoothingRadius, resolution,
        //        smoothingRadius, simulationFrameInterval, viscosityMultiplier,
        //        particleCount, particleMass,
        //        SOS, restDensity, gravity);
        //SimulationWindow.Show();
        //    this.Hide();

        #region GUI
        #region Preview Panel
        //private void pnl_SimulationPreview_Paint(object sender, PaintEventArgs e)
        //{

        //}
        #endregion

        #region Particle Mass
        private void tkb_ParticleMass_Scroll(object sender, EventArgs e)
        {
            float value = tkb_ParticleMass.Value / particleMassScale;
            txbR_ParticleMass.Text = value.ToString();
            particleMass = value;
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
                txbR_ParticleMass.BackColor = Color.Gray;
                txbR_ParticleMass.Text = "";
            }
            else
            {
                txb_ParticleMass.ForeColor = Color.Black;
                tkb_ParticleMass.Enabled = true;
                txbR_ParticleMass.BackColor = Color.White;
            }
        }

        #endregion


        #region Graphics Smoothing Radius
        private void tkb_GraphicsSmoothingRadius_Scroll(object sender, EventArgs e)
        {
            float i = tkb_GraphicsSmoothingRadius.Value / graphicsSmoothingRadiusScale;
            txbR_GraphicsSmoothingRadius.Text = i.ToString();
            graphicsSmoothingRadius = i;
        }
        #endregion
        #region Graphics Refresh Rate
        private void tkb_GraphicsRefreshRate_Scroll(object sender, EventArgs e)
        {
            float i = tkb_GraphicsRefreshRate.Value / graphicsRefreshRateScale;
            txbR_GraphicsRefreshRate.Text = i.ToString();
            graphicsRefreshRate = i;
        }
        #endregion
        #region Graphics Resolution
        private void tkb_GraphicsResolution_Scroll(object sender, EventArgs e)
        {
            int i = tkb_GraphicsResolution.Value / graphicsResolutionScale;
            txbR_GraphicsResolution.Text = i.ToString();
            graphicsResolution = i;
        }
        #endregion

        #endregion

        private void btn_WindTunnelPreset_Click(object sender, EventArgs e)
        {
            simMode = SimulationMode.WindTunnel;
            loadPreset();

            btn_WindTunnelPreset.BackColor = Color.LightBlue;
            btn_FreePlayPreset.BackColor = Color.White;
        }

        private void btn_FreePlayPreset_Click(object sender, EventArgs e)
        {
            simMode = SimulationMode.FreePlay;
            loadPreset();

            btn_FreePlayPreset.BackColor = Color.LightBlue;
            btn_WindTunnelPreset.BackColor = Color.White;
        }

        private void loadPreset()
        {
            if (simMode == SimulationMode.FreePlay)
            {
                settings = SimulationPresets.FreePlay();

                #region set trackbars
                tkb_Gravity.Value = 0;
                tkb_SOS.Value = 300;
                tkb_RestDensity.Value = 100;
                tkb_ViscosityMultiplier.Value = 25;
                tkb_SmoothingRadius.Value = 400;
                #endregion
                disableManualSettings();
            }
            else if (simMode == SimulationMode.WindTunnel)
            {
                settings = SimulationPresets.WindTunnel();

                #region set trackbars
                tkb_Gravity.Value = 0;
                tkb_SOS.Value = 500;
                tkb_RestDensity.Value = 200;
                tkb_ViscosityMultiplier.Value = 10;
                tkb_SmoothingRadius.Value = 300;
                #endregion
                disableManualSettings();
            }
        }

        private void btn_EditSettings_Click(object sender, EventArgs e)
        {
            enableManualSettings();
        }

        private void enableManualSettings()
        {
            whiteSettings();
            manualEdit = true;
            unlockTrackbars();
            unlockAutoMass();
        }
        private void disableManualSettings()
        {
            graySettings();
            manualEdit = false;
            lockTrackbars();
            lockAutoMass();
        }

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
            #region txbR
            txbR_ParticleMass.BackColor = Color.White;
            txbR_Gravity.BackColor = Color.White;
            txbR_SOS.BackColor = Color.White;
            txbR_RestDensity.BackColor = Color.White;
            txbR_ViscosityMultiplier.BackColor = Color.White;
            txbR_SmoothingRadius.BackColor = Color.White;
            txbR_SimRefreshRate.BackColor = Color.White;
            #endregion
            btn_WindTunnelPreset.BackColor = Color.White;
            btn_FreePlayPreset.BackColor = Color.White;
        }

        public void graySettings()
        {
            #region txb
            txb_ParticleMass.ForeColor = SystemColors.WindowFrame;
            txb_Gravity.ForeColor = SystemColors.WindowFrame;
            txb_SOS.ForeColor = SystemColors.WindowFrame;
            txb_RestDensity.ForeColor = SystemColors.WindowFrame;
            txb_ViscosityMultiplier.ForeColor = SystemColors.WindowFrame;
            txb_SmoothingRadius.ForeColor = SystemColors.WindowFrame;
            txb_SimRefreshRate.ForeColor = SystemColors.WindowFrame;
            #endregion
            #region txbR
            txbR_ParticleMass.BackColor = SystemColors.ScrollBar;
            txbR_Gravity.BackColor = SystemColors.ScrollBar;
            txbR_SOS.BackColor = SystemColors.ScrollBar;
            txbR_RestDensity.BackColor = SystemColors.ScrollBar;
            txbR_ViscosityMultiplier.BackColor = SystemColors.ScrollBar;
            txbR_SmoothingRadius.BackColor = SystemColors.ScrollBar;
            txbR_SimRefreshRate.BackColor = SystemColors.ScrollBar;
            #endregion
        }

        #region locks
        public void lockTrackbars()
        {
            tkb_ParticleMass.Enabled = false;
            tkb_Gravity.Enabled = false;
            tkb_SOS.Enabled = false;
            tkb_RestDensity.Enabled = false;
            tkb_ViscosityMultiplier.Enabled = false;
            tkb_SmoothingRadius.Enabled = false;
            tkb_SimRefreshRate.Enabled = false;
        }
        public void unlockTrackbars()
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
        #endregion
    }
}
