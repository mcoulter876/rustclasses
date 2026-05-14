using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Facepunch;
using Facepunch.Utility;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000733 RID: 1843
public class VDDraw : SingletonComponent<global::VDDraw>, IServerComponent
{
	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x060043BE RID: 17342 RVA: 0x0019696C File Offset: 0x00194B6C
	public static bool isRecording
	{
		get
		{
			return SingletonComponent<global::VDDraw>.Instance != null && SingletonComponent<global::VDDraw>.Instance._isRecording;
		}
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x060043BF RID: 17343 RVA: 0x00196988 File Offset: 0x00194B88
	private static string logDirectoryPath
	{
		get
		{
			return Path.Combine(UnityEngine.Application.persistentDataPath, "Logs");
		}
	}

	// Token: 0x060043C0 RID: 17344 RVA: 0x0019699C File Offset: 0x00194B9C
	[ServerVar]
	public static void SetIsRecording(ConsoleSystem.Arg arg)
	{
		bool flag = arg.HasArgs(1) ? arg.GetBool(0, false) : (!SingletonComponent<global::VDDraw>.Instance._isRecording);
		if (SingletonComponent<global::VDDraw>.Instance._isRecording == flag)
		{
			if (SingletonComponent<global::VDDraw>.Instance._isRecording)
			{
				arg.ReplyWith("Already recording");
				return;
			}
			arg.ReplyWith("Not recording");
			return;
		}
		else
		{
			if (flag)
			{
				SingletonComponent<global::VDDraw>.Instance.StartRecording();
				arg.ReplyWith("Recording started");
				return;
			}
			SingletonComponent<global::VDDraw>.Instance.StopRecording();
			arg.ReplyWith("Recording stopped");
			return;
		}
	}

	// Token: 0x060043C1 RID: 17345 RVA: 0x00196A2C File Offset: 0x00194C2C
	private void StartRecording()
	{
		if (this._isRecording)
		{
			return;
		}
		this._isRecording = true;
		if (!Directory.Exists(global::VDDraw.logDirectoryPath))
		{
			Directory.CreateDirectory(global::VDDraw.logDirectoryPath);
		}
		global::VDDraw.ManageLogFiles();
		this.currentLogPath = global::VDDraw.GetNewLogFilePath();
		UnityEngine.Application.quitting += this.StopRecording;
	}

	// Token: 0x060043C2 RID: 17346 RVA: 0x00196A84 File Offset: 0x00194C84
	private void StopRecording()
	{
		if (!this._isRecording)
		{
			return;
		}
		this._isRecording = false;
		Stopwatch stopwatch = Stopwatch.StartNew();
		this.SaveLogs();
		stopwatch.Stop();
		UnityEngine.Debug.Log(string.Format("VDDraw: Saved logs in {0} ms", stopwatch.ElapsedMilliseconds));
		stopwatch.Reset();
		this.CompressCurrentLog();
		stopwatch.Stop();
		UnityEngine.Debug.Log(string.Format("VDDraw: Compressed logs in {0} ms", stopwatch.ElapsedMilliseconds));
		this.currentLogPath = null;
		UnityEngine.Application.quitting -= this.StopRecording;
	}

	// Token: 0x060043C3 RID: 17347 RVA: 0x00196B14 File Offset: 0x00194D14
	private static bool ShouldRecord(string label)
	{
		return SingletonComponent<global::VDDraw>.Instance._isRecording && !global::VDDraw.disabledLabels.Contains(label);
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x00196B34 File Offset: 0x00194D34
	public static void Log(global::BaseEntity entity, bool display, string label, string message)
	{
		if (!entity.IsValid())
		{
			return;
		}
		if (global::VDDraw.ShouldRecord(label))
		{
			VDDrawEntry vddrawEntry = Pool.Get<VDDrawEntry>();
			vddrawEntry.entityName = global::VDDraw.GetEntityReadableName(entity);
			vddrawEntry.label = label;
			vddrawEntry.frame = Time.frameCount;
			vddrawEntry.category = VDDrawEntry.Category.Log;
			vddrawEntry.message = message;
			SingletonComponent<global::VDDraw>.Instance.logEntries.Enqueue(vddrawEntry);
		}
	}

	// Token: 0x060043C5 RID: 17349 RVA: 0x00196B94 File Offset: 0x00194D94
	public static void Line(global::BaseEntity entity, bool display, string label, Vector3 start, Vector3 end, Color color, float duration = 0f)
	{
		if (!entity.IsValid())
		{
			return;
		}
		if (global::VDDraw.ShouldRecord(label))
		{
			VDDrawEntry vddrawEntry = Pool.Get<VDDrawEntry>();
			vddrawEntry.entityName = global::VDDraw.GetEntityReadableName(entity);
			vddrawEntry.label = label;
			vddrawEntry.frame = Time.frameCount;
			vddrawEntry.category = VDDrawEntry.Category.Line;
			vddrawEntry.start = start;
			vddrawEntry.end = end;
			vddrawEntry.color = color;
			SingletonComponent<global::VDDraw>.Instance.logEntries.Enqueue(vddrawEntry);
		}
	}

	// Token: 0x060043C6 RID: 17350 RVA: 0x00196C04 File Offset: 0x00194E04
	public static void Text(global::BaseEntity entity, bool display, string label, string message, Vector3 position, Color color, float duration = 0f, float scaleMulti = 1f, bool alsoLog = false)
	{
		if (!entity.IsValid())
		{
			return;
		}
		if (global::VDDraw.ShouldRecord(label))
		{
			VDDrawEntry vddrawEntry = Pool.Get<VDDrawEntry>();
			vddrawEntry.entityName = global::VDDraw.GetEntityReadableName(entity);
			vddrawEntry.label = label;
			vddrawEntry.frame = Time.frameCount;
			vddrawEntry.category = VDDrawEntry.Category.Text;
			vddrawEntry.start = position;
			vddrawEntry.message = message;
			vddrawEntry.color = color;
			SingletonComponent<global::VDDraw>.Instance.logEntries.Enqueue(vddrawEntry);
		}
		if (alsoLog)
		{
			global::VDDraw.Log(entity, display, label, message);
		}
	}

	// Token: 0x060043C7 RID: 17351 RVA: 0x00196C84 File Offset: 0x00194E84
	public static void Sphere(global::BaseEntity entity, bool display, string label, Vector3 position, float size, Color color, float duration = 0f)
	{
		if (!entity.IsValid())
		{
			return;
		}
		if (global::VDDraw.ShouldRecord(label))
		{
			VDDrawEntry vddrawEntry = Pool.Get<VDDrawEntry>();
			vddrawEntry.entityName = global::VDDraw.GetEntityReadableName(entity);
			vddrawEntry.label = label;
			vddrawEntry.frame = Time.frameCount;
			vddrawEntry.category = VDDrawEntry.Category.Sphere;
			vddrawEntry.start = position;
			vddrawEntry.sizeX = size;
			vddrawEntry.color = color;
			SingletonComponent<global::VDDraw>.Instance.logEntries.Enqueue(vddrawEntry);
		}
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x00196CF4 File Offset: 0x00194EF4
	public static void Box(global::BaseEntity entity, bool display, string label, Vector3 center, Quaternion rotation, Vector3 size, Color color, float duration = 0f)
	{
		if (!entity.IsValid())
		{
			return;
		}
		if (global::VDDraw.ShouldRecord(label))
		{
			VDDrawEntry vddrawEntry = Pool.Get<VDDrawEntry>();
			vddrawEntry.entityName = global::VDDraw.GetEntityReadableName(entity);
			vddrawEntry.label = label;
			vddrawEntry.frame = Time.frameCount;
			vddrawEntry.category = VDDrawEntry.Category.Box;
			vddrawEntry.start = center;
			vddrawEntry.end = rotation * Vector3.forward;
			vddrawEntry.sizeX = size.x;
			vddrawEntry.sizeY = size.y;
			vddrawEntry.sizeZ = size.z;
			vddrawEntry.color = color;
			SingletonComponent<global::VDDraw>.Instance.logEntries.Enqueue(vddrawEntry);
		}
	}

	// Token: 0x060043C9 RID: 17353 RVA: 0x00196D98 File Offset: 0x00194F98
	private static string GetNewLogFilePath()
	{
		string str = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		return Path.Combine(global::VDDraw.logDirectoryPath, "VDDraw_" + str + ".vddraw");
	}

	// Token: 0x060043CA RID: 17354 RVA: 0x00196DD4 File Offset: 0x00194FD4
	public static string GetLastLogFilePath()
	{
		List<FileInfo> list = (from f in new DirectoryInfo(global::VDDraw.logDirectoryPath).GetFiles("VDDraw_*")
		orderby f.CreationTime
		select f).ToList<FileInfo>();
		if (list.Count == 0)
		{
			return null;
		}
		return list.Last<FileInfo>().FullName;
	}

	// Token: 0x060043CB RID: 17355 RVA: 0x00196E34 File Offset: 0x00195034
	private void CompressCurrentLog()
	{
		using (TimeWarning.New("VDDraw:CompressCurrentLog", 0))
		{
			string lastLogFilePath = global::VDDraw.GetLastLogFilePath();
			byte[] array = File.ReadAllBytes(lastLogFilePath);
			array = Facepunch.Utility.Compression.Compress(array);
			File.WriteAllBytes(lastLogFilePath + ".gz", array);
			File.Delete(lastLogFilePath);
		}
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x00196E94 File Offset: 0x00195094
	private void SaveLogs()
	{
		using (TimeWarning.New("VDDraw:SaveLogs", 0))
		{
			using (FileStream fileStream = new FileStream(this.currentLogPath, FileMode.Append, FileAccess.Write, FileShare.None, 4096, false))
			{
				VDDrawEntry proto;
				while (this.logEntries.TryDequeue(out proto))
				{
					proto.WriteToStream(fileStream, true, 2097152);
					Pool.Free<VDDrawEntry>(ref proto);
				}
			}
		}
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x00196F1C File Offset: 0x0019511C
	private static void ManageLogFiles()
	{
		List<FileInfo> list = (from f in new DirectoryInfo(global::VDDraw.logDirectoryPath).GetFiles("VDDraw_*")
		orderby f.CreationTime
		select f).ToList<FileInfo>();
		if (list.Count > 10)
		{
			int num = list.Count - 10;
			for (int i = 0; i < num; i++)
			{
				UnityEngine.Debug.Log("Deleting log file: " + list[i].FullName);
				list[i].Delete();
			}
		}
	}

	// Token: 0x060043CE RID: 17358 RVA: 0x00196FB0 File Offset: 0x001951B0
	public static string GetEntityReadableName(global::BaseEntity entity)
	{
		string name = entity.GetType().Name;
		string str = "_";
		NetworkableId id = entity.net.ID;
		return name + str + id.ToString();
	}

	// Token: 0x0400313F RID: 12607
	private const int maxLogFiles = 10;

	// Token: 0x04003140 RID: 12608
	private const string prefix = "VDDraw";

	// Token: 0x04003141 RID: 12609
	private const string extension = "vddraw";

	// Token: 0x04003142 RID: 12610
	private const string compressionExtension = "gz";

	// Token: 0x04003143 RID: 12611
	private const float saveIntervalSeconds = 60f;

	// Token: 0x04003144 RID: 12612
	private ConcurrentQueue<VDDrawEntry> logEntries = new ConcurrentQueue<VDDrawEntry>();

	// Token: 0x04003145 RID: 12613
	private bool _isRecording;

	// Token: 0x04003146 RID: 12614
	private string currentLogPath;

	// Token: 0x04003147 RID: 12615
	private static readonly HashSet<string> disabledLabels = new HashSet<string>
	{
		"speed",
		"ground snap",
		"fsm tick",
		"targeting scores",
		"fire",
		"food",
		"aim",
		"shots"
	};
}
