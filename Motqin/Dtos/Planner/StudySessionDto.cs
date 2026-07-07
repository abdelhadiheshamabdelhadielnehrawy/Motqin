namespace Motqin.Dtos.Planner
{
    public record StudySessionDto
    (
        string UserID,
        DateTime PlannedStart,
        int PlannedDurationMinutes,
        int? SpacesRepititionSessionId
    );
}
