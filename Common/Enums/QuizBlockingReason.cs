namespace exam_system.Common.Enums;

public enum QuizStartBlockReason
{
    NotOpen = 0,
    Closed = 1,
    NotEnrolled = 2,
    AttemptsExhausted = 3,
    AnotherActiveAttempt = 4,
    AttemptPendingFinalization=5
}