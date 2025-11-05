using JetBrains.Metadata.Reader.Impl;

namespace ReSharperPlugin.UnrealSharp.Metadata;

public static class UnrealSharpTypes
{
    public static readonly ClrTypeName UClassAttribute = new("UnrealSharp.Attributes.UClassAttribute");
    public static readonly ClrTypeName UStructAttribute = new("UnrealSharp.Attributes.UStructAttribute");
    public static readonly ClrTypeName UEnumAttribute = new("UnrealSharp.Attributes.UEnumAttribute");
    public static readonly ClrTypeName UInterfaceAttribute = new("UnrealSharp.Attributes.UInterfaceAttribute");
    public static readonly ClrTypeName UFunctionAttribute = new("UnrealSharp.Attributes.UFunctionAttribute");
    public static readonly ClrTypeName UPropertyAttribute = new("UnrealSharp.Attributes.UPropertyAttribute");
    public static readonly ClrTypeName USingleDelegateAttribute = new("UnrealSharp.Attributes.USingleDelegateAttribute");
    public static readonly ClrTypeName UMultiDelegateAttribute = new("UnrealSharp.Attributes.UMultiDelegateAttribute");
}