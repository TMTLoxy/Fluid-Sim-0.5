using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fluid_Sim_0._5
{
    public enum SimulationMode
    {
        WindTunnel,
        FreePlay
    }
    public enum FluidType
    {
        Water,
        Air
    }
    public class SimulationSettings
    {
        public int particleCount { get; set; }
        public float particleMass { get; set; }

        public float gravity { get; set; }
        public float SOS { get; set; }
        public float restDensity { get; set; }
        public float viscosityMultiplier { get; set; }
        public float smoothingRadius { get; set; }
        public float simRefreshRate { get; set; }

        public SimulationMode Mode { get; set; }
    }
    
    public static class SimulationPresets
    {
        public static SimulationSettings WindTunnel()
        {
            return new SimulationSettings
            {
                particleCount = 2000,
                particleMass = 1.115f,
                gravity = 9.81f,
                SOS = 25f,
                restDensity = 0.5f,
                viscosityMultiplier = 0.25f,
                smoothingRadius = 20f,
                simRefreshRate = 60f,
                Mode = SimulationMode.WindTunnel
            };
        }
        public static SimulationSettings FreePlay()
        {
            return new SimulationSettings
            {
                particleCount = 1500,
                particleMass = 1.115f,
                gravity = 9.81f,
                SOS = 15f,
                restDensity = 0.5f,
                viscosityMultiplier = 0.25f,
                smoothingRadius = 20f,
                simRefreshRate = 60f,
                Mode = SimulationMode.FreePlay
            };
        }
    }
}
