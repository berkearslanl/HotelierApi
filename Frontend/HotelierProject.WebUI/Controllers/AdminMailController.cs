using HotelierProject.WebUI.Models.Mail;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System;

namespace HotelierProject.WebUI.Controllers
{
    public class AdminMailController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(AdminMailViewModel model)
        {
            MimeMessage mimeMessage = new MimeMessage();
            MailboxAddress mailboxAddressFrom = new MailboxAddress("göndericiAdı", "göndericiMail");
            mimeMessage.From.Add(mailboxAddressFrom);
            MailboxAddress mailboxAddressTo = new MailboxAddress("User", model.ReceiverMail);
            mimeMessage.To.Add(mailboxAddressTo);

            var body = new BodyBuilder();
            body.HtmlBody = GetMailTemplate(model); 

            mimeMessage.Body = body.ToMessageBody();
            mimeMessage.Subject = model.Subject;

            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Connect("smtp.gmail.com", 587, false);
            smtpClient.Authenticate("göndericiMail", "uygulamaSifresi");
            smtpClient.Send(mimeMessage);
            smtpClient.Disconnect(true);

            return View();
        }

        private string GetMailTemplate(AdminMailViewModel model)
        {
            return $@"
    <!DOCTYPE html>
    <html lang='tr'>
    <head>
      <meta charset='UTF-8' />
      <meta name='viewport' content='width=device-width, initial-scale=1.0'/>
    </head>
    <body style='margin:0;padding:0;background-color:#f4f6f8;font-family:Arial,sans-serif;'>
      <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f4f6f8;padding:40px 0;'>
        <tr>
          <td align='center'>
            <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff;border-radius:12px;overflow:hidden;border:1px solid #e2e8f0;'>
              
              <!-- HEADER -->
              <tr>
                <td style='background-color:#6259ca;padding:32px 40px;text-align:center;'>
                  <h1 style='margin:0;color:#ffffff;font-size:24px;font-weight:700;letter-spacing:1px;'>🏨 Hotelier</h1>
                  <p style='margin:6px 0 0;color:#c7c4f0;font-size:13px;'>Otel Yönetim Sistemi</p>
                </td>
              </tr>

              <!-- SUBJECT BAR -->
              <tr>
                <td style='background-color:#f0effc;padding:16px 40px;border-bottom:1px solid #e2e8f0;'>
                  <p style='margin:0;font-size:13px;color:#6259ca;font-weight:600;text-transform:uppercase;letter-spacing:0.5px;'>Konu</p>
                  <p style='margin:4px 0 0;font-size:16px;color:#1a1a2e;font-weight:600;'>{model.Subject}</p>
                </td>
              </tr>

              <!-- BODY -->
              <tr>
                <td style='padding:36px 40px;'>
                  <p style='margin:0 0 16px;font-size:15px;color:#374151;line-height:1.7;'>{model.Body.Replace("\n", "<br/>")}</p>
                </td>
              </tr>

              <!-- DIVIDER -->
              <tr>
                <td style='padding:0 40px;'>
                  <hr style='border:none;border-top:1px solid #e2e8f0;margin:0;'/>
                </td>
              </tr>

              <!-- FOOTER -->
              <tr>
                <td style='padding:24px 40px;text-align:center;'>
                  <p style='margin:0;font-size:12px;color:#9ca3af;'>Bu e-posta <strong>Hotelier Admin Paneli</strong> üzerinden gönderilmiştir.</p>
                  <p style='margin:6px 0 0;font-size:12px;color:#9ca3af;'>© {DateTime.Now.Year} Hotelier. Tüm hakları saklıdır.</p>
                </td>
              </tr>

            </table>
          </td>
        </tr>
      </table>
    </body>
    </html>";
        }
    }
}
