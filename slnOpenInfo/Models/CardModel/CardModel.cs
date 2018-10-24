using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.CardModel
{
    public abstract class CardModel
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
    }
}