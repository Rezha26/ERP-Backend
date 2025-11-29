using Dapper;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Configuration;
using ERPMono.Model;
using ERPMono.Repository;

using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
using MailKit.Security;
using Org.BouncyCastle.Crypto.Agreement;
using static ERPMono.Model.Notif;
using RestSharp;
using Newtonsoft.Json;
using Npgsql;
using static ERPMono.Model.Login;
using System.Text;
using System.Reflection.Metadata.Ecma335;

namespace ERPMono.Services
{
    public class GeneralService
    {
        IConfigurationBuilder builder;
        IConfigurationRoot config ;
        public GeneralService()
        {
            builder = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json")
                            .AddEnvironmentVariables();
            config = builder.Build();
        }
        public IDbConnection Connection//Mengembalikan koneksi ke database sesuai connectionString
        {
            get
            {
                var connectionstring = config["connectionstring"];
                return new NpgsqlConnection(connectionstring);
            }
        }

        public string smtphost//Mengembalikan konfigurasi smtphost
        {
            get
            {
                var api = config["smtphost"];
                return api;
            }
        }
        public string Emailfrom//Mengembalikan konfigurasi Emailfrom
        {
            get
            {
                var api = config["Emailfrom"];
                return api;
            }
        }
        public string EmailUsername//Mengembalikan konfigurasi EmailUsername
        {
            get
            {
                var api = config["EmailUsername"];
                return api;
            }
        }
        public string EmailPassword//Mengembalikan konfigurasi EmailPassword
        {
            get
            {
                var api = config["Password"];
                return api;
            }
        }
        public string EmailPort//Mengembalikan konfigurasi EmailPort
        {
            get
            {
                var api = config["port"];
                return api;
            }
        }
        public string NotifClickAction//Mengembalikan konfigurasi NotifClickAction
        {
            get
            {
                var api = config["notifClickAction"];
                return api;
            }
        }

        public string resetUrl
        {
            get
            {
                var res = config["resetUrl"];
                return res;
            }
        }

        public async Task sendMail(string tujuan, string messagebody, string username, string Subject)//Mengirim email
        {
            string smtphost = this.smtphost;
            string Emailfrom = this.Emailfrom;
            string Username = this.EmailUsername;
            string Password = this.EmailPassword;
            int port = int.Parse(this.EmailPort);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("ERP-AA", Emailfrom));
            message.To.Add(new MailboxAddress(username, tujuan));
            message.Subject = Subject;
            message.Body = new TextPart("plain")
            {
                Text = messagebody
            };
            using (var client = new SmtpClient())
            {
                //For demo-purposes, accept all SSL certificates (in case the server supports STARTTLS)
                try
                {
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    client.Timeout = 30000;
                    //client.Connect(smtphost, port, true);
                    client.Connect(smtphost, port, SecureSocketOptions.StartTls);

                    //Note: only needed if the SMTP server requires authentication
                    client.Authenticate(Username, Password);
                    client.Send(message);
                    client.Disconnect(true);
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"SMTP Error: {ex.Message}");
                    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                    throw;


                }

            }

        }
        private static Random random = new Random();//Inisialisasi class Random
        public string RandomString(int length)//Generate string secara acak dengan panjang sesuai length
        {
            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public string GenerateNoTrans(string tableName,string columnName, string prefix, IDbConnection conn, IDbTransaction trans = null)
        {
            try
            {
                string newKode = "";
                string lastKode = conn.Query<string>($"SELECT {columnName} FROM {tableName} ORDER BY createddate DESC LIMIT 1",transaction: trans).FirstOrDefault();

                try
                {
                    if (lastKode != null || lastKode != "")
                    {
                        int kodeNumber = int.Parse(lastKode.Substring(6, 5)) + 1;
                        newKode = string.Format("{0}{1}{2}", prefix, DateTime.Now.ToString("yyMM"), kodeNumber.ToString("00000"));
                        return newKode;
                    }
                }
                catch {}
                return newKode = string.Format("{0}{1}{2}", prefix, DateTime.Now.ToString("yyMM"), "00001");
             
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw new Exception("Error while generating code");

            }
        }

        public salt salt(string password)//Generate salt dan hash password
        {
            try
            {
                salt salted = new salt();
                byte[] salt = new byte[128 / 8];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }
                // Console.WriteLine($"Salt: {Convert.ToBase64String(salt)}");

                //derive a 256-bit subkey (use HMACSHA1 with 10,000 iterations)
                string hashed = hash(salt, password);
                // Console.WriteLine($"Hashed: {hashed}");
                salted.garem = Convert.ToBase64String(salt);
                salted.hashed = hashed;
                return salted;
            }
            catch (Exception e)
            {
                return null;
            }

        }
        public string hash(byte[] salt, string password)//Hash password
        {
            try
            {
                //derive a 256-bit subkey (use HMACSHA1 with 10,000 iterations)
                string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA1,
                    iterationCount: 10000,
                    numBytesRequested: 256 / 8));
                // Console.WriteLine($"Hashed: {hashed}");

                return hashed;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public ms_user GetUserByToken(string username)//Mengambil user sesuai claim emailAddress
        {
            using (IDbConnection conn = Connection)
                try
                {
                    conn.Open();
                    string query = @"SELECT u.* FROM ms_user u LEFT JOIN ms_role r ON u.role = r.id WHERE username = @username";
                    var datas = conn.Query<ms_user>(query, new { username }).FirstOrDefault();
                    if (datas != null)
                    {
                        return datas;
                    }
                    conn.Close();
                    return null;
                }
                catch (Exception ex)
                {
                    return null;
                }
        }

        public async Task<notifres> SendNotif(string tokenuserid, string title, string message, int idnotif, string click_action)//Mengirim notifikasi ke Firebase
        {
            try
            {

                var client = new RestClient("https://fcm.googleapis.com/fcm/send");
                var request = new RestRequest();
                var debug = "";
                var adisajson = "";
                //request.AddHeader("cache-control", "no-cache");
                string apikey = "key=AAAALLCWCBw:APA91bEycxRiPBuBxtiBYi_oEX61znvfeHpmvqKseStG9KT2nU7tFdo8stkKp4EbyGJRjwjqZEOBu22kNAf1Z69rh0Gaf4tgV1TQlmg0lMP39ak2IQdbM7E9ghdQx2BzDUuywmb3ecEl";
                request.AddHeader("content-type", "application/json; charset=utf-8");
                request.AddHeader("Authorization", apikey);

                notiffirebase body = new notiffirebase();
                body.to = tokenuserid;
                body.priority = "high";
                body.click_action = "notification";
                sendnotif d = new sendnotif();
                d.body = message;
                d.title = title;
                d.idnotif = idnotif;
                d.sound = "default";
                body.notification = d;
                request.AddJsonBody(JsonConvert.SerializeObject(body));

                var rest = await client.ExecutePostAsync(request);
                var result = System.Text.Json.JsonSerializer.Deserialize<notifres>(rest?.Content);
                return result;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);

            }
        }

        public bool IsValidEmail(string email)//Check apakah email valid
        {
            try
            {
                var address = new System.Net.Mail.MailAddress(email);
                return  address.Address == email;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
