namespace IP.Verification.Application.Authorization;

public enum BatchActorStatus { Current, Inactive, Unavailable }
public sealed record BatchActorResolution(BatchActorStatus Status, VerificationActor? Actor = null);
public interface IBatchActorResolver
{
    // Trusted current issuer/subject mapping for an already accepted command. No bearer
    // token is stored or replayed. ResourceAuthorizer still checks all current grants.
    Task<BatchActorResolution> ResolveAsync(string issuer, Guid subject, CancellationToken cancellationToken);
}
