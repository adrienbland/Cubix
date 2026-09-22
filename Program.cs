using System;
using CoreLogistics.ECS;
using CoreLogistics.ECS.Systems;

namespace CoreLogistics
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Initialisation du Core...");
            
            // On crée un monde pouvant contenir 10 000 objets
            EcsWorld world = new EcsWorld(10000);
            MovementSystem movement = new MovementSystem();

            // On crée une seule entité (Ex: Un minerai sur un tapis)
            int item = world.CreateEntity();
            world.AddPosition(item, 0, 0);
            world.AddVelocity(item, 10, 0); // Vitesse de 10 vers la droite

            Console.WriteLine($"Position de départ : X={world.Positions[item].X}");

            // On simule 10 frames de jeu (à 60 FPS, deltaTime = 0.016f)
            for (int frame = 1; frame <= 10; frame++)
            {
                movement.Update(world, 0.016f);
                Console.WriteLine($"Frame {frame} | Nouvelle Position X : {world.Positions[item].X}");
            }
        }
    }
}