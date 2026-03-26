
namespace Serazz.ProvideConsumeSystem
{
    public interface IConsumer<TResource> 
        where TResource : IResource
    {
        System.Predicate<TResource> CreateFilter() => default;
        bool CanConsume(TResource resource) => true;
        void Consume(TResource resource);
    }

    public interface IConsumer<TResource, TResourceType> : IConsumer<TResource>
        where TResource     : IResource<TResourceType>
        where TResourceType : struct, System.Enum
    {
        System.Predicate<TResourceType> CreateTypeFilter() => default;
    }
}
