using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace OpenData.Helpers.Config
{
	public class Log
	{
		public void WriteLogFile(string message, string path)
		{
			//Static object lockLog = new object();
			var lockLog = "";

			DateTime date = DateTime.Now;

			string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
			string today = date.ToString("yyy-MM-dd");

			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}


			//DownloadCout();

			lock (lockLog)
			{
				//File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
				File.AppendAllText(path + @"\" + today + ".txt", "\r\n" + todaytime + ":" + message);
			}
		}
	}
}