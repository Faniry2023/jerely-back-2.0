using System.Net;
using System.Net.Mail;

namespace Jerely_api.Services
{
    public class SmtpEmailService
    {
        public async Task SendEmailAsync(string recipientAddress, string subject, string htmlBody)
        {
            // Configuration de l'adresse email de l'expéditeur et du mot de passe des applications
            var fromAddress = new MailAddress("Samikah23@gmail.com", "Jerely - equipe");
            var toAddress = new MailAddress(recipientAddress);
            const string fromPassword = "nbcrpszebrwzrmno";

            using var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587, // Port pour TLS
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            })
            
            await smtp.SendMailAsync(message);
            //Console.WriteLine("Email envoyé avec succès !");
        }

        public Task SendVerificationCodeAsync(string  recipientAddress, string subject, string code)
            => SendEmailAsync(recipientAddress, subject, BuildVerificationEmailHtml(recipientAddress,code));

        public Task CreationNewAccount(string recipientAddress,string subject, string name)
            => SendEmailAsync(recipientAddress,subject,CreationEmailHtml(recipientAddress,name));

        private string BuildVerificationEmailHtml(string email, string verificationCode)
        {
            return $@"
                <!DOCTYPE html>
                <html lang=""fr"">
                <head>
                    <meta charset=""UTF-8"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                </head>
                <body style=""margin:0; padding:0; background-color:#010A1B; font-family:Arial, Helvetica, sans-serif;"">

                    <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                           style=""background-color:#010A1B; padding:45px 15px;"">
                        <tr>
                            <td align=""center"">

                                <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                                       style=""max-width:520px; background-color:#071327; border-radius:16px; overflow:hidden; border:1px solid #1B2B43;"">

                                    <!-- Header -->
                                    <tr>
                                        <td style=""padding:28px 35px; border-bottom:1px solid #1B2B43;"">
                                            <h1 style=""margin:0; color:#FE5442; font-size:26px; font-weight:bold; letter-spacing:0.5px;"">
                                                JERELY
                                            </h1>
                                            <p style=""margin:6px 0 0; color:#AAB5C7; font-size:12px;"">
                                                Votre espace de création de plateformes
                                            </p>
                                        </td>
                                    </tr>

                                    <!-- Content -->
                                    <tr>
                                        <td style=""padding:35px;"">

                                            <h2 style=""margin:0 0 18px; color:#F5F7FB; font-size:23px;"">
                                                Bienvenue sur JERELY ! 👋
                                            </h2>

                                            <p style=""margin:0 0 15px; color:#AAB5C7; font-size:14px; line-height:1.7;"">
                                                Bonjour,
                                            </p>

                                            <p style=""margin:0 0 20px; color:#AAB5C7; font-size:14px; line-height:1.7;"">
                                                Nous sommes ravis de vous accueillir sur JERELY !
                                                Pour finaliser la création de votre compte et profiter
                                                de toutes nos fonctionnalités, veuillez confirmer
                                                votre adresse email à l'aide du code de vérification ci-dessous.
                                            </p>

                                            <!-- Email -->
                                            <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                                                   style=""background-color:#0D1B32; border-radius:10px; margin-bottom:25px;"">
                                                <tr>
                                                    <td style=""padding:15px 18px;"">
                                                        <p style=""margin:0 0 6px; color:#AAB5C7; font-size:11px; text-transform:uppercase; letter-spacing:1px;"">
                                                            Adresse email
                                                        </p>
                                                        <p style=""margin:0; color:#F5F7FB; font-size:14px; font-weight:bold; word-break:break-all;"">
                                                            {email}
                                                        </p>
                                                    </td>
                                                </tr>
                                            </table>

                                            <!-- Verification Code -->
                                            <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                                                   style=""background-color:#0D1B32; border:1px solid #FE5442; border-radius:12px;"">
                                                <tr>
                                                    <td align=""center"" style=""padding:25px 15px;"">

                                                        <p style=""margin:0 0 15px; color:#AAB5C7; font-size:12px; text-transform:uppercase; letter-spacing:1.5px;"">
                                                            Votre code de vérification
                                                        </p>

                                                        <p style=""margin:0; color:#FE5442; font-size:34px; font-weight:bold; letter-spacing:9px;"">
                                                            {verificationCode}
                                                        </p>

                                                    </td>
                                                </tr>
                                            </table>

                                            <p style=""margin:25px 0 0; color:#AAB5C7; font-size:13px; line-height:1.7;"">
                                                Saisissez ce code dans l'application pour vérifier
                                                votre adresse email et activer votre compte.
                                            </p>

                                            <p style=""margin:15px 0 0; color:#FF7769; font-size:12px; line-height:1.6;"">
                                                🔒 Pour votre sécurité, ne partagez jamais ce code avec quelqu'un d'autre.
                                            </p>

                                            <p style=""margin:25px 0 0; color:#AAB5C7; font-size:13px; line-height:1.7;"">
                                                À très bientôt sur JERELY !<br/>
                                                <strong style=""color:#F5F7FB;"">L'équipe JERELY</strong>
                                            </p>

                                        </td>
                                    </tr>

                                    <!-- Footer -->
                                    <tr>
                                        <td align=""center"" style=""background-color:#050F20; padding:20px 25px; border-top:1px solid #1B2B43;"">
                                            <p style=""margin:0; color:#71839F; font-size:11px; line-height:1.6;"">
                                                Cet email a été envoyé automatiquement.
                                                Merci de ne pas y répondre.
                                            </p>
                                            <p style=""margin:10px 0 0; color:#FE5442; font-size:12px; font-weight:bold;"">
                                                JERELY
                                            </p>
                                            <p style=""margin:5px 0 0; color:#71839F; font-size:10px;"">
                                                © {DateTime.UtcNow.Year} JERELY. Tous droits réservés.
                                            </p>
                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>
                    </table>

                </body>
                </html>";
        }

        private string CreationEmailHtml(string email, string name)
        {
            return $@"
                <!DOCTYPE html>
                <html lang=""fr"">
                <head>
                    <meta charset=""""UTF-8"""">
                    <meta name=""""viewport"""" content=""""width=device-width, initial-scale=1.0"""">
                </head>
                <body style=""""margin:0; padding:0; background-color:#010A1B; font-family:Arial, Helvetica, sans-serif;"""">

                    <table role=""""presentation"""" width=""""100%"""" cellpadding=""""0"""" cellspacing=""""0""""
                           style=""""background-color:#010A1B; padding:45px 15px;"""">
                        <tr>
                            <td align=""""center"""">

                                <table role=""""presentation"""" width=""""100%"""" cellpadding=""""0"""" cellspacing=""""0""""
                                       style=""""max-width:520px; background-color:#071327; border-radius:16px; overflow:hidden; border:1px solid #1B2B43;"""">

                                    <!-- Header -->
                                    <tr>
                                        <td style=""""padding:28px 35px; border-bottom:1px solid #1B2B43;"""">
                                            <h1 style=""""margin:0; color:#FE5442; font-size:26px; font-weight:bold; letter-spacing:0.5px;"""">
                                                JERELY
                                            </h1>
                                            <p style=""""margin:6px 0 0; color:#AAB5C7; font-size:12px;"""">
                                                Votre espace de création de plateformes
                                            </p>
                                        </td>
                                    </tr>

                                    <!-- Content -->
                                    <tr>
                                        <td style=""""padding:35px;"""">

                                            <h2 style=""""margin:0 0 18px; color:#F5F7FB; font-size:23px;"""">
                                                Bienvenue sur JERELY ! 👋
                                            </h2>

                                            <p style=""""margin:0 0 15px; color:#AAB5C7; font-size:14px; line-height:1.7;"""">
                                                Bonjour {name},
                                            </p>

                                            <p style=""""margin:0 0 20px; color:#AAB5C7; font-size:14px; line-height:1.7;"""">
                                                Votre compte a été créé avec succès. Vous pouvez désormais découvrir notre plateforme et commencer à donner vie à vos projets
                                            </p>

                                            <!-- Email -->
                                            <table role=""""presentation"""" width=""""100%"""" cellpadding=""""0"""" cellspacing=""""0""""
                                                   style=""""background-color:#0D1B32; border-radius:10px; margin-bottom:25px;"""">
                                                <tr>
                                                    <td style=""""padding:15px 18px;"""">
                                                        <p style=""""margin:0 0 6px; color:#AAB5C7; font-size:11px; text-transform:uppercase; letter-spacing:1px;"""">
                                                            Adresse email
                                                        </p>
                                                        <p style=""""margin:0; color:#F5F7FB; font-size:14px; font-weight:bold; word-break:break-all;"""">
                                                            {{email}}
                                                        </p>
                                                    </td>
                                                </tr>
                                            </table>


                                            <p style=""""margin:25px 0 0; color:#AAB5C7; font-size:13px; line-height:1.7;"""">
                                                À très bientôt sur JERELY !<br/>
                                                <strong style=""""color:#F5F7FB;"""">L'équipe JERELY</strong>
                                            </p>

                                        </td>
                                    </tr>

                                    <!-- Footer -->
                                    <tr>
                                        <td align=""""center"""" style=""""background-color:#050F20; padding:20px 25px; border-top:1px solid #1B2B43;"""">
                                            <p style=""""margin:0; color:#71839F; font-size:11px; line-height:1.6;"""">
                                                Cet email a été envoyé automatiquement.
                                                Merci de ne pas y répondre.
                                            </p>
                                            <p style=""""margin:10px 0 0; color:#FE5442; font-size:12px; font-weight:bold;"""">
                                                JERELY
                                            </p>
                                            <p style=""""margin:5px 0 0; color:#71839F; font-size:10px;"""">
                                                © {{DateTime.UtcNow.Year}} JERELY. Tous droits réservés.
                                            </p>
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
