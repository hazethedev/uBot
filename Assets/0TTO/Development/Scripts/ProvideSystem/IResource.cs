
namespace Serazz.ProvideConsumeSystem
{
    public interface IResource { }

    public interface IResource<TResourceType> : IResource
    {
        TResourceType GetResourceType();
    }

    public enum ResourceType
    {
        None,
        Stackable,
        Collectible,
        Money,
    }
}
