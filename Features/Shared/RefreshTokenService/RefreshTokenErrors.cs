namespace exam_system.Features.Shared.RefreshTokenService
{
    public static class RefreshTokenErrors
    {
        public static RequestResponse<T> Unauthorized<T>() =>
            RequestResponse<T>.Fail(StatusCodes.Status401Unauthorized,
                new Dictionary<string, string[]>
                {
                    ["refreshToken"] = ["Refresh token is invalid or expired."]
                });
    }
}
