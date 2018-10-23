namespace IP_Web.Models
{
    public class JsTreeModel
    {
        public string data;
        public JsTreeAttribute attributes;
        public JsTreeModel[] children;
    }

    public class JsTreeAttribute
    {
        public string id;
        public bool selected;
    }
}