using System;
using System.Collections.Immutable;
using System.Linq;
using JetBrains.Annotations;
using JetBrains.ReSharper.Daemon.UsageChecking;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CodeAnnotations;
using JetBrains.ReSharper.Psi.CSharp;
using ReSharperPlugin.UnrealSharp.Metadata;

namespace ReSharperPlugin.UnrealSharp.Inspections;

[Language(typeof(CSharpLanguage))]
public class UnrealSharpUsageInspectionSuppressor : IUsageInspectionsSuppressor
{
    private const string FlagsProperty = "Flags";
    private static readonly ImmutableArray<PropertyFlags> PropertyUsageFlags =
    [
        PropertyFlags.BlueprintVisible,
        PropertyFlags.BlueprintCallable
    ];

    private static readonly ImmutableArray<string> PropertyUsageProperties =
    [
        "BlueprintGetter",
        "BlueprintSetter",
        "BlueprintAccessors"
    ];
    
    private static readonly ImmutableArray<FunctionFlags> FunctionUsageFlags =
    [
        FunctionFlags.BlueprintCallable,
        FunctionFlags.BlueprintPure
    ];
    
    public ImplicitUseFlags SuppressUsageInspectionsOnElement(IDeclaredElement element)
    {
        const ImplicitUseKindFlags typeFlags = ImplicitUseKindFlags.Access |
                                               ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature;
        return element switch
        {
            IClass classElement when classElement.HasAttributeInstance(UnrealSharpTypes.UClassAttribute, false) => new ImplicitUseFlags(typeFlags),
            IStruct structElement when structElement.HasAttributeInstance(UnrealSharpTypes.UStructAttribute, false) =>
                new ImplicitUseFlags(typeFlags),
            IInterface interfaceElement when
                interfaceElement.HasAttributeInstance(UnrealSharpTypes.UInterfaceAttribute, false) => new
                    ImplicitUseFlags(typeFlags),
            IEnum enumElement when enumElement.HasAttributeInstance(UnrealSharpTypes.UEnumAttribute, false) => new
                ImplicitUseFlags(typeFlags),
            IDelegate delegateElement when delegateElement.HasAttributeInstance(UnrealSharpTypes.USingleDelegateAttribute, false) || delegateElement.HasAttributeInstance(UnrealSharpTypes.UMultiDelegateAttribute, false) => new ImplicitUseFlags(typeFlags),
            IProperty property => GetPropertyUsageFlags(property),
            IMethod method => GetFunctionUseFlags(method),
            _ => ImplicitUseFlags.Empty
        };
    }

    private static ImplicitUseFlags GetPropertyUsageFlags(IProperty property)
    {
        var upropertyUsage = property.GetAttributeInstances(UnrealSharpTypes.UPropertyAttribute, false)
            .FirstOrDefault();
        if (upropertyUsage is null) return ImplicitUseFlags.Empty;
        
        var nativeFlags = GetPropertyFlags(upropertyUsage);
        if (PropertyUsageFlags.Any(x => nativeFlags.HasFlag(x)) || HasValidUsageProperty(upropertyUsage, PropertyUsageProperties))
        {
            return new ImplicitUseFlags(ImplicitUseKindFlags.Access);
        }

        return ImplicitUseFlags.Empty;
    }

    private static ImplicitUseFlags GetFunctionUseFlags(IMethod method)
    {
        var ufunctionUsage = method.GetAttributeInstances(UnrealSharpTypes.UFunctionAttribute, false)
            .FirstOrDefault();
        if (ufunctionUsage is null) return ImplicitUseFlags.Empty;
        
        var nativeFlags = GetFunctionFlags(ufunctionUsage);
        return FunctionUsageFlags.Any(x => nativeFlags.HasFlag(x)) ? new ImplicitUseFlags(ImplicitUseKindFlags.Access) : ImplicitUseFlags.Empty;
    }

    private static PropertyFlags GetPropertyFlags(IAttributeInstance upropertyAttribute)
    {
        return (PropertyFlags) GetNativeFlags(upropertyAttribute, (long) PropertyFlags.None);
    }

    private static FunctionFlags GetFunctionFlags(IAttributeInstance ufunctionAttribute)
    {
        return (FunctionFlags) GetNativeFlags(ufunctionAttribute, (long) FunctionFlags.None);
    }

    private static ulong GetNativeFlags(IAttributeInstance attributeInstance, ulong defaultValue)
    {
        return new[] { attributeInstance.NamedParameter(FlagsProperty), attributeInstance.PositionParameter(0) }
            .Where(x => x is { IsBadValue: false, IsConstant: true, ConstantValue.Kind: ConstantValueKind.Ulong })
            .Select(x => x.ConstantValue.UlongValue)
            .DefaultIfEmpty(defaultValue)
            .FirstOrDefault();
    }

    private static bool HasValidUsageProperty(IAttributeInstance attributeInstance, ImmutableArray<string> properties)
    {
        return properties.Any(x => attributeInstance.NamedParameter(x) is { IsBadValue: false });
    }
}