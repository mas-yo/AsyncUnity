using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public interface IInitializable
    {
        public UniTask InitializeAsync();
    }
}