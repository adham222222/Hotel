using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
namespace Hotel.HelperMethods
{
	public class EmailService
	{
		public static bool SendEmail
			(string from,string to , string Message)
		{
			MimeMessage message = new MimeMessage();

			message.From.Add(new MailboxAddress("Hotely", from));

			message.To.Add(MailboxAddress.Parse(to));

			message.Subject = "Hotel Application Email";

			message.Body = new TextPart("plain")
			{
				Text = Message
			};

			string email = "adhamnajy@gmail.com";



			string password2 = "adham@#$%&()";

			SmtpClient smtpClient = new SmtpClient();

			try
			{
				smtpClient.Connect("smtp.gmail.com", 465, true);
				smtpClient.Authenticate(email, "dhtq mgst yonh vnwb");
				smtpClient.Send(message);
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Failed to send email: {ex.Message}");
				return false;
			}
			finally
			{
				smtpClient.Disconnect(true);
				smtpClient.Dispose();
			}

		}
	}
}
