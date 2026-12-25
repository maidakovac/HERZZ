namespace Herzz.Model.Schedule;

public sealed record AbsenceResponse
{
    public required int Id { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
    public required string Reason { get; init; }
}
