using DevelopMel.Tools.Identity.Authentication;

namespace ApiTemplateNamespace;

internal sealed class UnscopedIdentitySession : IIdentitySessionScope
{
    public ValueTask<long?> ResolveTenantIdAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<long?>(null);
    }
}
