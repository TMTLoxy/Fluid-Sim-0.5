using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Fluid_Sim_0._5
{
    internal class Particle
    {
        private Vector2 prevPos;
        private Vector2 pos;
        private Vector2 vel;

        public Particle()
        {

        }

        public void predictPosition(float dt)
        {
            prevPos = pos;
            pos = prevPos + (vel * dt);
        }

        public Vector2 getCell(float cellWidth)
        {
            int cellX = (int)(pos.X / cellWidth);
            int cellY = (int)(pos.Y / cellWidth);
            return new Vector2(cellX, cellY);
        }
    }
}
