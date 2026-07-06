namespace AuditFlow.Application.Findings;

public sealed class FindingQueryService(IFindingRepository repository)
{
    public async Task<FindingDto?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var finding = await repository.GetByIdAsync(id, cancellationToken);
        return finding is null ? null : FindingMapper.ToDto(finding);
    }
}
