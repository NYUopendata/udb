namespace IP_Web.Service.System.Interface
{
    public interface ISysSequenceService
    {
        string GetSysDateTime();

        string GetsysKey(string SeqID);

        string[] GetsysKey(string SeqID, int Count);
    }
}