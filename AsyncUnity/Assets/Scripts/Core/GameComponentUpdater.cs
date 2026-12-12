using System;
using System.Collections.Generic;
using System.Linq;
using AsyncUnity.Core;

namespace Core
{
    public struct GameEntityAccessor
    {
        public Func<IEnumerable<GameEntityBase>> GetEntitiesFunc { get; init; }
        
    }

    public struct GameEntityWithDeleteFlag
    {
        public GameEntityBase Entity;
        public bool DeleteFlag;
    }

    public static class GameComponentUpdater
    {

        public static void Update<TUpdate>(IEnumerable<GameEntityBase> entities, Func<TUpdate> func) where TUpdate : GameComponent
        {
            foreach (var entity in entities)
            {
                if (!entity.HasComponent<TUpdate>())
                {
                    continue;
                }
                entity.SetComponent(func());
            }
        }

        public static void UpdateInSameEntity<TRef, TUpdate>(IEnumerable<GameEntityBase> entities, Func<TRef, TUpdate> func)
            where TUpdate : GameComponent 
            where TRef : GameComponent
        {
            foreach (var entity in entities)
            {
                if (entity.HasComponent<TUpdate>() &&
                    entity.TryGetComponent(out TRef refComponent))
                {
                    entity.SetComponent(func(refComponent));
                }
            }
        }
        public static void UpdateInSameEntity<TRef1, TRef2, TUpdate>(IEnumerable<GameEntityBase> entities, Func<TRef1, TRef2, TUpdate> func)
            where TUpdate : GameComponent 
            where TRef1 : GameComponent
            where TRef2 : GameComponent
        {
            foreach (var entity in entities)
            {
                if (entity.HasComponent<TUpdate>() &&
                    entity.TryGetComponent(out TRef1 refComponent1) &&
                    entity.TryGetComponent(out TRef2 refComponent2))
                {
                    entity.SetComponent(func(refComponent1, refComponent2));
                }
            }
        }
        public static void UpdateWithAllEntities<TRef, TUpdate>(IEnumerable<GameEntityBase> entities, Func<TRef, TUpdate> func)
            where TUpdate : GameComponent 
            where TRef : GameComponent
        {
            foreach (var entity in entities)
            {
                if (!entity.HasComponent<TUpdate>())
                {
                    continue;
                }
                foreach (var e in entities)
                {
                    if (e.TryGetComponent(out TRef refComponent))
                    {
                        entity.SetComponent(func(refComponent));
                    }
                }
            }
        }

    }
}