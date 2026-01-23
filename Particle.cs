using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Fluid_Sim_0._5
{
    public class Particle
    {
        private Vector2 prevPos;
        private Vector2 pos;
        private Vector2 vel;
        private float mass;
        private List<Particle> neighbours;
        private bool needsRecycle = false;

        private float density;
        private float sqrDensity;
        private float pressure;

        private float relativeSpeed;
        private float speed;

        public Particle(float mass, Vector2 initialPos, Vector2 initialVel)
        {
            this.mass = mass;
            pos = initialPos;
            vel = initialVel;
            neighbours = new List<Particle>();
        }
        public void calculateNewPos(float dt)
        {
            pos = prevPos + vel * dt;
        }

        public void appendNeighbours(List<Particle> neighbours)
        {
            this.neighbours = neighbours;
        }

        public void predictPosition(float dt)
        {
            prevPos = pos;
            pos = prevPos + (vel * dt);
        }

        public void setDensity(float density)
        {
            this.density = density;
            sqrDensity = density * density;
        }
        public void setPressure(float pressure)
        {
            this.pressure = pressure;
        }
        public void addVelocity(Vector2 newVel)
        {
            vel += newVel;
        }
        public void setPos(Vector2 pos)
        {
            this.pos = pos;
        }
        public void setVel(Vector2 vel)
        {
            this.vel = vel;
        }
        public void appendPos(Vector2 append)
        {
            pos += append;
        }
        public void zeroVelX()
        {
            vel.X = 0;
        }
        public void zeroVelY()
        {
            vel.Y = 0;
        }
        public void markForRecycle()
        {
            needsRecycle = true;
        }
        public void unmarkForRecycle()
        {
            needsRecycle = false;
        }
        public void setRelativeSpeed(float relSpeed)
        {
            relativeSpeed = relSpeed;
        }
        public void setSpeed(float speed)
        {
            this.speed = speed;
        }

        public Vector2 Pos() => pos;
        public Vector2 Vel() => vel;
        public float Mass() => mass;
        public float Density() => density;
        public float SqrDensity() => sqrDensity;
        public float Pressure() => pressure;
        public List<Particle> getNeighbours() => neighbours;
        public bool NeedsRecycle() => needsRecycle;
        public float RelativeSpeed() => relativeSpeed;
        public float Speed() => speed;
    }
}
