using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;

namespace _197167JokerNEA
{
	public enum LogTarget
	{
		File, Database, EventLog
	}


	public class FileLogger
	{
		public string logFolder = null;
		private string filePath = null;
		private StreamWriter streamWriter = null;

		private static ReaderWriterLockSlim writeLock = new ReaderWriterLockSlim();
		private static readonly FileLogger instance = new FileLogger("poker");

		static FileLogger()
		{

		}

		private FileLogger()
		{

		}

		public static FileLogger Instance
		{
			get
			{
				return instance;
			}
		}

		public FileLogger(string logName)
		{
			this.filePath = "./"+logName+"_" +DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".txt";
			this.streamWriter = new StreamWriter(filePath);
		}
			
		public  void Log(string message)
		{
			DateTime now = DateTime.Now;
			message = now + " - " + message;
			writeLock.EnterWriteLock();
			try
			{
				
				streamWriter.WriteLine(message);
				streamWriter.Flush();
			}
			finally
			{
				writeLock.ExitWriteLock();
			}
		
		}

		public void Close()
		{
			streamWriter.Close();
		}

	}

}
