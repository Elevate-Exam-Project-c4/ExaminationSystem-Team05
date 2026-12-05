namespace exam_system.Features.Quizzes.AdminManageQuestions.DTO
{
    public record PagedResultDto<T>(IReadOnlyList<T> Items, int TotalCount, int PageIndex, int PageSize)
    {
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
