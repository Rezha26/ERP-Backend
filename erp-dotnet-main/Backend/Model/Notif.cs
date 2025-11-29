using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model
{
    public class Notif
    {
        public class notif
        {
            public int id { get; set; }
            public int userId { get; set; }
            public string title { get; set; }
            public string message { get; set; }
            public bool isRead { get; set; }
            public string createDate { get; set; }
        }
        public class notifres
        {
            public long multicast_id { get; set; }
            public int success { get; set; }
            public int failure { get; set; }
            public int canonical_ids { get; set; }
            public List<messageid> results { get; set; }
        }
        public class messageid
        {
            public string message_id { get; set; }
        }
        public class notiffirebase
        {
            public string to { get; set; }
            public string priority { get; set; }
            public string click_action { get; set; }
            public sendnotif notification { get; set; }
        }
        public class sendnotif
        {
            public string body { get; set; }
            public string title { get; set; }
            public int idnotif { get; set; }
            public string sound { get; set; }
        }
    }
}
