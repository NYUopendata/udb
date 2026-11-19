namespace IP.Verification.Domain;

public sealed record SignatureAttachmentState(Guid Id, bool Deleted);
public sealed record SignatureGroupState(Guid Id, long RequirementRevision, IReadOnlyList<SignatureAttachmentState> Attachments);
public enum SignatureDeletionDecision { Deleted, AlreadyDeleted, NotFound, NotCurrent, NotOpen, Closed }

internal sealed class SignatureGroup
{
    private readonly Guid id;
    internal long RequirementRevision { get; }
    private readonly Dictionary<Guid, SignatureAttachmentState> attachments = new();
    internal int Count => attachments.Count;
    internal bool HasDeleted => attachments.Values.Any(IsDeleted);
    internal SignatureGroup(SignatureGroupState state)
    {
        if (state.Id == Guid.Empty || state.RequirementRevision <= 0 || state.Attachments.Count == 0)
            throw new ArgumentException("A complete signature group is required.");
        id = state.Id;
        RequirementRevision = state.RequirementRevision;
        foreach (var attachment in state.Attachments)
            if (attachment.Id == Guid.Empty || !attachments.TryAdd(attachment.Id, attachment))
                throw new ArgumentException("Invalid or duplicate attachment.");
    }
    internal SignatureDeletionDecision Delete(Guid submission, Guid attachment)
    {
        if (id != submission) return SignatureDeletionDecision.NotCurrent;
        if (!attachments.TryGetValue(attachment, out var file)) return SignatureDeletionDecision.NotFound;
        if (file.Deleted) return SignatureDeletionDecision.AlreadyDeleted;
        attachments[attachment] = file with { Deleted = true };
        return SignatureDeletionDecision.Deleted;
    }
    internal SignatureGroupState Snapshot() => new(id, RequirementRevision, Array.AsReadOnly(attachments.Values.ToArray()));
    private bool IsDeleted(SignatureAttachmentState attachment) => attachment.Deleted;
}
