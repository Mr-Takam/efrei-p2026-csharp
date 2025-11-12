using Microsoft.Extensions.Caching.Memory;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly IResourceManager _resourceManager;
    private readonly ISystemManager _systemManager;
    private readonly ICacheManager _cacheManager;

    public SystemService(
        IResourceManager resourceManager, 
        ISystemManager systemManager,
        ICacheManager cacheManager)
    {
        _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
        _systemManager = systemManager ?? throw new ArgumentNullException(nameof(systemManager));
        _cacheManager = cacheManager ?? throw new ArgumentNullException(nameof(cacheManager));
    }

}


