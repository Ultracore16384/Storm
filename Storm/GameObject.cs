using System;
using System.Numerics;
using OpenTK;
using OpenTK.Mathematics;

namespace Storm
{
    struct BodyPhysics2D
    {
        public OpenTK.Mathematics.Vector2 _Position { get; private set; }
        public OpenTK.Mathematics.Vector2 _Velocity { get; private set; }

        public float _FrictionKoef { get; private set; }
        public float _Mass { get; private set; }

        public BodyPhysics2D(OpenTK.Mathematics.Vector2 pos, OpenTK.Mathematics.Vector2 velocity, float mass)
        {
            _Position = pos;
            _Velocity = velocity;
            SetFrictionKoef(0);
            _Mass = mass;
        }

        public void SetFrictionKoef(float frictionKoef)
        {
            _FrictionKoef = frictionKoef;
        }

        public void AddForce(OpenTK.Mathematics.Vector2 dir, float force)
        {
            float koef = force / _Mass;
            _Velocity += new OpenTK.Mathematics.Vector2(dir.X * koef, dir.Y * koef);
        }

        public void Update(float dt)
        {
            if (_Velocity.X != 0 || _Velocity.Y != 0)
            {
                OpenTK.Mathematics.Vector2 dir = _Velocity.Normalized();

                float frictionKoef = _FrictionKoef * _Mass;
                OpenTK.Mathematics.Vector2 frictionSumVector = new OpenTK.Mathematics.Vector2(-dir.X * frictionKoef, -dir.Y * frictionKoef);
                OpenTK.Mathematics.Vector2 multiple = new OpenTK.Mathematics.Vector2(Math.Min(1, _Velocity.X == 0 ? 0 : Math.Abs(_Velocity.X) / Math.Abs(frictionSumVector.X)),
                                                                                     Math.Min(1, _Velocity.Y == 0 ? 0 : Math.Abs(_Velocity.Y) / Math.Abs(frictionSumVector.Y)));

                _Velocity += new OpenTK.Mathematics.Vector2(float.IsNaN(multiple.X) ? 0 : frictionSumVector.X * multiple.X, float.IsNaN(multiple.Y) ? 0 : frictionSumVector.Y * multiple.Y);
            }

            _Position += new OpenTK.Mathematics.Vector2(_Velocity.X * dt, _Velocity.Y * dt);
        }
    }

    struct GameObject
    {
        private BodyPhysics2D _Physics;

        public GameObject(BodyPhysics2D Physics)
        {
            _Physics = Physics;
        }
    }
}
