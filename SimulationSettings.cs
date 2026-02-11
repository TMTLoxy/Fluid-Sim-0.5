using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fluid_Sim_0._5
{
    public enum SimulationMode
    {
        FreePlay,
        WindTunnel 
    }



    public enum StartingPosition
    {
        Random,
        Left,
        Top,
        Square
    }



    public class SimulationSettings
    {
        public float particleMass { get; set; }

        public float gravity { get; set; }
        public float SOS { get; set; }
        public float restDensity { get; set; }
        public float viscosityMultiplier { get; set; }
        public float smoothingRadius { get; set; }
        public float refreshRate { get; set; }
        public float windSpeed { get; set; }

        public SimulationMode Mode { get; set; }
        public StartingPosition StartingPosition { get; set; }
    }
    

    public static class SimulationPresets
    {
        public static SimulationSettings WindTunnel()
        {
            return new SimulationSettings
            {
                particleMass = 2.25f,
                gravity = 0f,
                SOS = 200f,
                restDensity = 0.005f,
                viscosityMultiplier = 0.25f,
                smoothingRadius = 15f,
                refreshRate = 60f,
                Mode = SimulationMode.WindTunnel,
                StartingPosition = StartingPosition.Random
            };
        }

        public static SimulationSettings FreePlay()
        {
            return new SimulationSettings
            {
                particleMass = 2.25f,
                gravity = 9.81f,
                SOS = 200f,
                restDensity = 0.005f,
                viscosityMultiplier = 0.25f,
                smoothingRadius = 15f,
                refreshRate = 60f,
                Mode = SimulationMode.FreePlay,
                StartingPosition = StartingPosition.Square
            };
        }
    }



    public class GraphicsSettings
    {
        public int particleCount { get; set; }
        public float smoothingRadius { get; set; }
        public float refreshRate { get; set; }
        public int resolution { get; set; }
    }

    

    public static class GraphicsPresets
    {
        public static GraphicsSettings high()
        {
            return new GraphicsSettings
            {
                particleCount = 3000,
                smoothingRadius = 40f,
                refreshRate = 30f,
                resolution = 4
            };
        }

        public static GraphicsSettings medium()
        {
            return new GraphicsSettings
            {
                particleCount = 2000,
                smoothingRadius = 30f,
                refreshRate = 20f,
                resolution = 2
            };
        }

        public static GraphicsSettings low()
        {
            return new GraphicsSettings
            {
                particleCount = 1500,
                smoothingRadius = 30f,
                refreshRate = 10f,
                resolution = 0
            };
        }
    }
}
