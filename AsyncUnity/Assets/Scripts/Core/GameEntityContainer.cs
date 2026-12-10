using System;
using System.Collections.Generic;
using AsyncUnity.Core;

namespace Core
{
    public struct GameEntityAccessor
    {
        public Func<IEnumerable<GameEntityBase>> GetEntitiesFunc { get; init; }
        
    }
    public class GameEntityContainer
    {
        private List<GameEntityBase> _entities = new();

        public void UpdateComponentInSameEntity<TRef, TUpdate>(Func<TRef, TUpdate> func)
            where TUpdate : GameComponent 
            where TRef : GameComponent
        {
            foreach (var entity in _entities)
            {
                if (entity.TryGetComponent(out TUpdate updateComponent) &&
                    entity.TryGetComponent(out TRef refComponent))
                {
                    entity.SetComponent(func(refComponent));
                }
            }
        }
        public void UpdateComponentWithAllEntities<TRef, TUpdate>(Func<TRef, TUpdate> func)
            where TUpdate : GameComponent 
            where TRef : GameComponent
        {
            foreach (var entity in _entities)
            {
                if (entity.TryGetComponent(out TUpdate updateComponent))
                {
                    foreach (var e in _entities)
                    {
                        if (e.TryGetComponent(out TRef refComponent))
                        {
                            entity.SetComponent(func(refComponent));
                        }
                    }

                }
            }
        }

        public void UpdateComponent()
        {
            
        }
        public void SetEventMakerFunction(Func<GameEntityBase, bool> selector, Func<GameEntityBase[], IReadOnlyList<GameEvent>> eventMaker)
        {
            
        }
    }
}