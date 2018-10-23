using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportExcel
{
    public partial  class Agent_Conn
    {
        private static Agent_Conn AgentConn;
        public static Agent_Conn ActiveucClient
        {
            get
            {
                if (AgentConn == null)
                {
                    AgentConn = new Agent_Conn();
                }
                return AgentConn;
            }
        }
    }
}
