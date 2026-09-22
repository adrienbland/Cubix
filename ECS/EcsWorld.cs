using CoreLogistics.ECS.Components;
using CoreLogistics.Utils;
using System;

namespace CoreLogistics.ECS
{
    public class EcsWorld
    {
        public readonly int MaxEntities;
        public int ActiveEntityCount { get; private set; } = 0;

        public ulong[] EntityMasks;
        public PositionComponent[] Positions;
        public VelocityComponent[] Velocities;

        public EcsWorld(int maxEntities)
        {
            MaxEntities = maxEntities;
            EntityMasks = new ulong[MaxEntities];
            Positions = new PositionComponent[MaxEntities];
            Velocities = new VelocityComponent[MaxEntities];
        }

        public int CreateEntity()
        {
            int id = ActiveEntityCount;
            EntityMasks[id] = ComponentMasks.None;
            ActiveEntityCount++;
            return id;
        }

        public void AddPosition(int id, float x, float y)
        {
            Positions[id] = new PositionComponent { X = x, Y = y };
            EntityMasks[id] |= ComponentMasks.Position;
        }

        public void AddVelocity(int id, float dx, float dy)
        {
            Velocities[id] = new VelocityComponent { Dx = dx, Dy = dy };
            EntityMasks[id] |= ComponentMasks.Velocity;
        }
    }
}