namespace IP_Web.Models
{
    public partial class Client
    {
        private static bool hostStatus;
        private static string dbType;
        private static string clientVersion;
        private static string moduleName;       //決定進入與顯示的模組
        private static string appPath;
        private static Client cClient;

        public static Client ActiveucClient
        {
            get
            {
                //if (cClient == null)
                //{
                cClient = new Client();
                //}
                return cClient;
            }
        }

        public static string LocalIP
        {
            get { return string.Empty; }
        }

        public static string LocalName
        {
            get { return string.Empty; }
        }
    }
}