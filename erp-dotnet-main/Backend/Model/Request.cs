using System;
using System.Collections.Generic;

namespace ERPMono.Model
{
    public class Request
    {
        public int id { get; set; }
        public string requestNo { get; set; }
        public int userId { get; set; }
        public int equipmentId { get; set; }
        public string equipment { get; set; }
        public string modelName { get; set; }
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
        public string description { get; set; }
        public string capture { get; set; }
        public string status { get; set; }
        public int agentId { get; set; }
        public List<RequestD> details { get;set; }
        public RequestUser user { get; set; }
        public DateTime createdate { get; set; }
        public int createBy { get; set; }
    }

    public class RequestD
    {
        public int idDetail { get; set; }
        public int requestId { get; set; }
        public int serviceId { get; set; }
        public string service { get; set; }
    }

    public partial class RequestUser
    {
        public string fullName { get; set; }
        public string emailAddress { get; set; }
        public string companyName { get; set; }
        public string telp { get; set; }
        
    }

    public class RequestLog
    {
        public int id { get; set; }
        public int requestId { get; set; }
        public string status { get; set; }
        public string note { get; set; }
        public DateTime createDate { get; set; }
        public int createBy { get; set; }
    }

}
