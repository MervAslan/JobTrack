namespace JobTrack.Application.Common;

// Generic sınıf: T yerine hangi tip verilirse o tipin sayfalı listesi olur.
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);