namespace Contracts;

public sealed record UpdateSocialNetworksRequest
{
    public IEnumerable<SocialNetworkDto> SocialNetworks { get; init; } = []; //можно сказать что это очистка
}