namespace ERPMono.Model
{
    public class GeoTag
    {
        public class geoTag
        {            
            public int userId { get; set; }
            public string fullName { get; set; }
            public string longitude { get; set; }
            public string latitude { get; set; }
        }
        public class geoTagUpdate
        {            
            public double longitude { get; set; }
            public double latitude { get; set; }
        }
    }
}
