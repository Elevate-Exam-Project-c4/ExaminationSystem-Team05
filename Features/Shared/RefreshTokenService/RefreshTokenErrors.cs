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

        public static RequestResponse<T> Conflict<T>() =>
            RequestResponse<T>.Fail(StatusCodes.Status409Conflict,
                new Dictionary<string, string[]>
                {
                    ["refreshToken"] = ["Could not refresh the session, please try again."]
                });

        public static RequestResponse<T> ServerError<T>() =>
            RequestResponse<T>.Fail(StatusCodes.Status500InternalServerError,
                new Dictionary<string, string[]>
                {
                    ["refreshToken"] = ["Could not refresh the session, please try again later."]
                });
    }
}
