using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed class SocialNetwork : ValueObject
{
    private SocialNetwork() { }
    
    public string Name { get; }
    public string Link { get; }
    
    public override string ToString() => $"name: {Name}, link: {Link}";

    private SocialNetwork(string name, string link)
    { 
        Name = name;
        Link = link;
    }
    
    public static Result<SocialNetwork, Error> Create(string name, string link)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(link))
            return Error.Validation("social.is.invalid", "Название соцсети и ссылка обязательны");

        var trimmedName = name.Trim();
        var trimmedLink = link.Trim();

        if (trimmedName.Length > Constants.MaxNameLength || trimmedLink.Length > Constants.MaxLinkLength)
            return Error.Validation("social.is.invalid", "Название или ссылка слишком длинные");
        
        var tryCreate = Uri.TryCreate(link, UriKind.RelativeOrAbsolute, out var uri)
                        && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
        if (!tryCreate)
            return Error.Validation("social.is.invalid", "Ссылка введена неверно");

        return Result.Success<SocialNetwork, Error>(new SocialNetwork(trimmedName, trimmedLink));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Link;
    }
}