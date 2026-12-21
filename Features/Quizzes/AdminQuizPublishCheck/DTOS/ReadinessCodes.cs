namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS
{
    public static class ReadinessCodes
    {
        public const string HasActiveQuestions = "HAS_ACTIVE_QUESTIONS";
        public const string NoDeletedOrInvalid = "NO_DELETED_OR_INVALID_CONTENT";
        public const string NoDuplicatePositions = "NO_DUPLICATE_POSITIONS";
        public const string ChoicesMinTwo = "CHOICES_MIN_TWO";
        public const string ChoicesDistinct = "CHOICES_DISTINCT";
        public const string SingleCorrectAnswer = "SINGLE_CORRECT_ANSWER";
        public const string ValidDuration = "VALID_DURATION";
        public const string ValidPassScore = "VALID_PASS_SCORE";
        public const string ValidMaxAttempts = "VALID_MAX_ATTEMPTS";
        public const string ValidDates = "VALID_DATES";

    }
}
