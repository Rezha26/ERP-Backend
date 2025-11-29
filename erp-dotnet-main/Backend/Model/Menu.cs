namespace ERPMono.Model
{
    public class Menu
    {
        public class menu
        {
            public int id { get; set; }
            public string menuName { get; set; }
            public string route { get; set; }
            public int isAkses { get; set; }
            public int isCreate { get; set; }
            public int isSpecialAction { get; set; }            
            public int menuOrder { get; set; }
        }
        public class menuAccess
        {
            public string menuName { get; set; }
            public string route { get; set; }
            public int access { get; set; }
            public string subLink { get; set; }
            public int menuOrder { get; set; }
            public string icon { get; set; }
        }
    }
}
