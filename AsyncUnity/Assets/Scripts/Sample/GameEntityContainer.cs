using System.Collections.Generic;
using System.Linq;
using AsyncUnity.Core;
using AsyncUnity.Sample.Entities;

namespace AsyncUnity.Sample
{
    public class GameEntityContainer
    {
        private List<GameEntityBase> _entities = new List<GameEntityBase>();


        public IEnumerable<GameEntityBase> Entities => _entities;

        public IEnumerable<GameEntityBase> GetInteractor(GameEntityBase entity)
        {
            // TODO use cache, index, or something

            if (entity is GameEntity<FieldObjectComponent> fieldObject)
            {
                foreach (var other in _entities)
                {
                    if (fieldObject.GetComponent().IsPlayerControlled && other is GameEntity<InputComponent>)
                    {
                        yield return other;
                    }

                    if (other is GameEntity<FieldObjectComponent>)
                    {
                        yield return other;
                    }
                }
            }
        }

        public void Add(GameEntityBase entity)
        {
            _entities.Add(entity);
        }
        
    }
}