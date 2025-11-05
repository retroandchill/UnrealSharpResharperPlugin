using JetBrains.Diagnostics;
using JetBrains.ReSharper.Daemon.UsageChecking;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.Resolve;
using JetBrains.ReSharper.Psi.Tree;
using ReSharperPlugin.UnrealSharp.Metadata;

namespace ReSharperPlugin.UnrealSharp.Inspections;

/// <summary>
/// Custom usage analyzer to ensure that UProperties are not falsely reported as being able to be marked static.
/// </summary>
[Language(typeof(CSharpLanguage))]
public class UnrealSharpUsageProcessor : ICustomUsageAnalysisProcessor
{
    public void ProcessElement(ITreeNode treeNode, IParameters parameters)
    {
        // Nothing to do here
    }

    public void ProcessMemberUsage(ITypeMember member, IReference reference, IParameters parameters)
    {

    }

    public void ProcessDeclaration(IDeclaration declaration, IDeclaredElement element, IParameters parameters)
    {
        if (element is IProperty property && property.HasAttributeInstance(UnrealSharpTypes.UPropertyAttribute, false))
        {
            parameters.UsageData.SetElementState(element, UsageState.CANNOT_BE_STATIC);
        }
    }
}