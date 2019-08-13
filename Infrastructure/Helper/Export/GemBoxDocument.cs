using GemBox.Document;
using GemBox.Document.Tables;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Export
{
    public class GemBoxDocument
    {
        public DocumentModel DocumentDmodel { get; set; }

        public GemBoxDocument()
        {
            Initial();
        }

        private void Initial()
        {
            ComponentInfo.SetLicense("DTFX-JTJQ-6R97-ZTWA");
            DocumentDmodel = new DocumentModel();
        }

        public virtual void RegisterStyle()
        {
            //DocumentDmodel.Styles.Add(SetDocumentAllTable());
        }

        public ParagraphStyle GetParagraphStyle(string Name)
        {
            return DocumentDmodel.Styles.Where(x => x.Name.Equals(Name)).SingleOrDefault() as ParagraphStyle;
        }

        public TableStyle GetTableStyle(string Name)
        {
            return DocumentDmodel.Styles.Where(x => x.Name.Equals(Name)).SingleOrDefault() as TableStyle;
        }

        public virtual Table CreateTable(DataTable TargetData, string[] Header, string[] Column, HorizontalAlignment[] ParagraphAlignment)
        {
            Table table = new Table(DocumentDmodel);
            return table;
        }
    }
}