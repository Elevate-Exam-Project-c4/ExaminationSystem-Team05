using System.Net;

namespace exam_system.Features.Shared.Email;

public static class OtpEmailTemplate
{
    public static string Verification(string fullName, string code, int expiryMinutes) => $"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>Verify your email</title>
        </head>
        <body style="margin:0;padding:0;background-color:#f1f5f9;">
          <!-- preheader (shown in the inbox preview) -->
          <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:#f1f5f9;">
            Your verification code is {code}. It expires in {expiryMinutes} minutes.
          </div>

          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f1f5f9;padding:32px 12px;">
            <tr>
              <td align="center">
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:480px;background-color:#ffffff;border-radius:12px;overflow:hidden;font-family:Arial,Helvetica,sans-serif;">

                  <!-- header -->
                  <tr>
                    <td align="center" style="background-color:#4f46e5;padding:28px 24px;">
                      <div style="font-size:22px;font-weight:bold;color:#ffffff;letter-spacing:0.5px;">Examination App</div>
                    </td>
                  </tr>

                  <!-- body -->
                  <tr>
                    <td style="padding:32px 32px 8px 32px;color:#0f172a;">
                      <h2 style="margin:0 0 12px 0;font-size:22px;color:#0f172a;">Verify your email</h2>
                      <p style="margin:0 0 8px 0;font-size:15px;line-height:24px;color:#334155;">
                        Hi {WebUtility.HtmlEncode(fullName)},
                      </p>
                      <p style="margin:0;font-size:15px;line-height:24px;color:#334155;">
                        Thanks for signing up. Use the code below to verify your email address and activate your account.
                      </p>
                    </td>
                  </tr>

                  <!-- code -->
                  <tr>
                    <td align="center" style="padding:24px 32px;">
                      <div style="display:inline-block;background-color:#eef2ff;border:1px dashed #6366f1;border-radius:10px;padding:16px 28px;">
                        <span style="font-family:'Courier New',Courier,monospace;font-size:34px;font-weight:bold;letter-spacing:10px;color:#4338ca;">{code}</span>
                      </div>
                      <p style="margin:14px 0 0 0;font-size:13px;color:#64748b;">
                        This code expires in <strong>{expiryMinutes} minutes</strong>.
                      </p>
                    </td>
                  </tr>

                  <!-- security note -->
                  <tr>
                    <td style="padding:0 32px 28px 32px;">
                      <p style="margin:0;font-size:13px;line-height:20px;color:#64748b;border-top:1px solid #e2e8f0;padding-top:16px;">
                        If you didn't create an account, you can safely ignore this email.
                        Never share this code with anyone.
                      </p>
                    </td>
                  </tr>

                  <!-- footer -->
                  <tr>
                    <td align="center" style="background-color:#f8fafc;padding:16px 24px;">
                      <p style="margin:0;font-size:12px;color:#94a3b8;">
                        &copy; {DateTime.UtcNow.Year} Examination App. All rights reserved.
                      </p>
                    </td>
                  </tr>

                </table>
              </td>
            </tr>
          </table>
        </body>
        </html>
        """;

    public static string PasswordReset(string fullName, string code, int expiryMinutes) => $"""
    <!DOCTYPE html>
    <html lang="en">
    <head>
      <meta charset="utf-8">
      <meta name="viewport" content="width=device-width, initial-scale=1">
      <title>Reset your password</title>
    </head>
    <body style="margin:0;padding:0;background-color:#f1f5f9;">
      <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:#f1f5f9;">
        Your password reset code is {code}. It expires in {expiryMinutes} minutes.
      </div>

      <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f1f5f9;padding:32px 12px;">
        <tr>
          <td align="center">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:480px;background-color:#ffffff;border-radius:12px;overflow:hidden;font-family:Arial,Helvetica,sans-serif;">

              <tr>
                <td align="center" style="background-color:#4f46e5;padding:28px 24px;">
                  <div style="font-size:22px;font-weight:bold;color:#ffffff;letter-spacing:0.5px;">Examination App</div>
                </td>
              </tr>

              <tr>
                <td style="padding:32px 32px 8px 32px;color:#0f172a;">
                  <h2 style="margin:0 0 12px 0;font-size:22px;color:#0f172a;">Reset your password</h2>
                  <p style="margin:0 0 8px 0;font-size:15px;line-height:24px;color:#334155;">
                    Hi {WebUtility.HtmlEncode(fullName)},
                  </p>
                  <p style="margin:0;font-size:15px;line-height:24px;color:#334155;">
                    We received a request to reset your password. Use the code below to continue.
                  </p>
                </td>
              </tr>

              <tr>
                <td align="center" style="padding:24px 32px;">
                  <div style="display:inline-block;background-color:#eef2ff;border:1px dashed #6366f1;border-radius:10px;padding:16px 28px;">
                    <span style="font-family:'Courier New',Courier,monospace;font-size:34px;font-weight:bold;letter-spacing:10px;color:#4338ca;">{code}</span>
                  </div>
                  <p style="margin:14px 0 0 0;font-size:13px;color:#64748b;">
                    This code expires in <strong>{expiryMinutes} minutes</strong>.
                  </p>
                </td>
              </tr>

              <tr>
                <td style="padding:0 32px 28px 32px;">
                  <p style="margin:0;font-size:13px;line-height:20px;color:#64748b;border-top:1px solid #e2e8f0;padding-top:16px;">
                    If you didn't request a password reset, you can safely ignore this email.
                    Never share this code with anyone.
                  </p>
                </td>
              </tr>

              <tr>
                <td align="center" style="background-color:#f8fafc;padding:16px 24px;">
                  <p style="margin:0;font-size:12px;color:#94a3b8;">
                    &copy; {DateTime.UtcNow.Year} Examination App. All rights reserved.
                  </p>
                </td>
              </tr>

            </table>
          </td>
        </tr>
      </table>
    </body>
    </html>
    """;
}