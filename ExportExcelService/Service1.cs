using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace ExportExcelService
{
    public partial class Service1 : ServiceBase
    {
        public bool IsRunning { get; internal set; }

        private Timer Timer;
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            Timer = new Timer();

            Timer.Elapsed += new ElapsedEventHandler(Timer_Elapsed);

            Timer.Interval = 10 * 1000;

            Timer.Start();
        }


        private void Timer_Elapsed(object sender, ElapsedEventArgs e)

        {


            eventLog1.WriteEntry("Timer Ticked.");
            
        }

        protected override void OnStop()
        {
            if (!this.IsRunning)
            {
                return;
            }
            eventLog1.WriteEntry("Stop Timer.");
            Timer.Stop();
            Timer = null;
        }
    }
}
