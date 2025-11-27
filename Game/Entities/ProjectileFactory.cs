using System;
using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Entities
{
    public static class ProjectileFactory
    {
        public static Entity CreateProjectile(Vector2 position, float rotation, WeaponComponent weapon)
        {
            var entity = GameManager.Instance.EntityManager.CreateEntity();

            // Calculate velocity vector from rotation
            float radians = rotation * (float)(Math.PI / 180f);
            Vector2 direction = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));

            entity.AddComponent(new TransformComponent { Position = position, Rotation = rotation });
            entity.AddComponent(new VelocityComponent { Velocity = direction * weapon.ProjectileSpeed, MaxSpeed = weapon.ProjectileSpeed });
            entity.AddComponent(new SpriteComponent { Color = Color.Yellow, Size = new Size(10, 5), Shape = "Rectangle" });
            entity.AddComponent(new ColliderComponent { Size = new Size(10, 5), Tag = "Projectile", IsTrigger = true });
            
            // Projectile lifetime could be managed by a system or simple check
            
            return entity;
        }
    }
}
