using System.Net;

namespace exam_system.Features.Shared.Email;

public static class OtpEmailTemplate
{
    public static string Verification(string fullName, string code, int expiryMinutes) => $"""
         <div style="font-family:Arial,sans-serif">
           <h2>Verify your email</h2>
           <p>Hi {WebUtility.HtmlEncode(fullName)},</p>
           <p>Your verification code is:</p>
           <p style="font-size:28px;font-weight:bold;letter-spacing:6px">{code}</p>
           <p>This code expires in {expiryMinutes} minutes. If you did not create an account, ignore this email.</p>
         </div>
         """;
}