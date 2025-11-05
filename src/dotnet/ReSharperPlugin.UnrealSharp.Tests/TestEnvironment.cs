using System.Threading;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.ReSharper.Feature.Services;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.TestFramework;
using JetBrains.TestFramework;
using JetBrains.TestFramework.Application.Zones;
using NUnit.Framework;

[assembly: Apartment(ApartmentState.STA)]

namespace ReSharperPlugin.UnrealSharp.Tests
{
    [ZoneDefinition]
    public class UnrealSharpPluginTestEnvironmentZone : ITestsEnvZone, IRequire<PsiFeatureTestZone>, IRequire<IUnrealSharpPluginZone> { }

    [ZoneMarker]
    public class ZoneMarker : IRequire<ICodeEditingZone>, IRequire<ILanguageCSharpZone>, IRequire<UnrealSharpPluginTestEnvironmentZone> { }

    [SetUpFixture]
    public class UnrealSharpPluginTestsAssembly : ExtensionTestEnvironmentAssembly<UnrealSharpPluginTestEnvironmentZone> { }
}
