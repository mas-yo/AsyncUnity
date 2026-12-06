using Cysharp.Threading.Tasks;

namespace Core
{
    public interface IInitializable
    {
        public UniTask InitializeAsync();
    }
}