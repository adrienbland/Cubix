using CoreLogistics.ECS.Components;
using CoreLogistics.Utils;

namespace CoreLogistics.ECS.Systems
{
    public class MovementSystem
    {
        // Ce système n'agit QUE sur les lignes qui ont une Position ET une Vitesse
        private readonly ulong _signature = ComponentMasks.Position | ComponentMasks.Velocity;

        public void Update(EcsWorld world, float deltaTime)
        {
            for (int i = 0; i < world.ActiveEntityCount; i++)
            {
                if ((world.EntityMasks[i] & _signature) == _signature)
                {
                    world.Positions[i].X += world.Velocities[i].Dx * deltaTime;
                    world.Positions[i].Y += world.Velocities[i].Dy * deltaTime;
                }
            }
        }
    }
}