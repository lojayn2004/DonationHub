using System.Globalization;
using System.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace DonationHub.Application.UnitTests.TestSupport;

internal static class TestStringLocalizerFactory
{
    public static IStringLocalizer<TResource> Create<TResource>()
    {
        var resourceManager = new ResourceManager(
            typeof(TResource).FullName!,
            typeof(TResource).Assembly);
        var localizer = new Mock<IStringLocalizer<TResource>>();

        localizer
            .Setup(value => value[It.IsAny<string>()])
            .Returns((string key) => new LocalizedString(
                key,
                resourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key));

        localizer
            .Setup(value => value[It.IsAny<string>(), It.IsAny<object[]>()])
            .Returns((string key, object[] arguments) =>
            {
                var template = resourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
                return new LocalizedString(
                    key,
                    string.Format(CultureInfo.CurrentCulture, template, arguments));
            });

        return localizer.Object;
    }
}
