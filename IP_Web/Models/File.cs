using System;
using System.Data;

namespace IP_Web.Models
{
    public class ExistingFilesModel
    {
        private DataTable UploadedFiles;

        public ExistingFilesModel()
        {
        }

        public DataTable GetUploadedFiles()
        {
            return UploadedFiles;
        }

        public void AddAFile(string FileName, int Size, string ContentType, Byte[] FileData)
        {
        }

        public void DeleteAFile(int ID)
        {
        }
    }
}