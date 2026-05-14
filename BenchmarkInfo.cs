using System;
using System.Text;
using Facepunch;
using Rust.Workshop;
using TMPro;
using UnityEngine;

// Token: 0x02000619 RID: 1561
public class BenchmarkInfo : SingletonComponent<global::BenchmarkInfo>
{
	// Token: 0x06004045 RID: 16453 RVA: 0x00185394 File Offset: 0x00183594
	private void Start()
	{
		string text = Environment.MachineName + "\n";
		text = text + SystemInfo.operatingSystem + "\n";
		text += string.Format("{0:0}GB RAM\n", (double)SystemInfo.systemMemorySize / 1024.0);
		text = text + SystemInfo.processorType + "\n";
		text += string.Format("{0} ({1:0}GB)\n", SystemInfo.graphicsDeviceName, (double)SystemInfo.graphicsMemorySize / 1024.0);
		text += "\n";
		text = string.Concat(new string[]
		{
			text,
			BuildInfo.Current.Build.Node,
			" / ",
			BuildInfo.Current.Scm.Date,
			"\n"
		});
		text = string.Concat(new string[]
		{
			text,
			BuildInfo.Current.Scm.Repo,
			"/",
			BuildInfo.Current.Scm.Branch,
			"#",
			BuildInfo.Current.Scm.ChangeId,
			"\n"
		});
		text = string.Concat(new string[]
		{
			text,
			BuildInfo.Current.Scm.Author,
			" - ",
			BuildInfo.Current.Scm.Comment,
			"\n"
		});
		this.SystemInfoText.text = text;
	}

	// Token: 0x06004046 RID: 16454 RVA: 0x00185524 File Offset: 0x00183724
	private void Update()
	{
		if (this.timeSinceUpdated < 0.25f)
		{
			return;
		}
		this.timeSinceUpdated = 0f;
		this.sb.Clear();
		this.sb.AppendLine(global::BenchmarkInfo.BenchmarkTitle);
		this.sb.AppendLine(global::BenchmarkInfo.BenchmarkSubtitle);
		this.sb.AppendLine();
		this.sb.Append(global::Performance.current.frameRate).Append(" FPS");
		this.sb.Append(" / ").Append(global::Performance.current.frameTime.ToString("0.0")).Append("ms");
		this.sb.AppendLine().Append(global::Performance.current.memoryAllocations).Append(" MB");
		this.sb.Append(" / ").Append(global::Performance.current.memoryCollections).Append(" GC");
		this.sb.AppendLine().Append(global::Performance.current.memoryUsageSystem).Append(" RAM");
		this.sb.AppendLine().Append(global::Performance.current.loadBalancerTasks).Append(" TASKS");
		this.sb.Append(" / ").Append(Rust.Workshop.WorkshopSkin.QueuedCount).Append(" SKINS");
		this.sb.Append(" / ").Append(global::Performance.current.invokeHandlerTasks).Append(" INVOKES");
		this.sb.AppendLine();
		this.sb.AppendLine(DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString());
		this.PerformanceText.text = this.sb.ToString();
	}

	// Token: 0x04002CD0 RID: 11472
	public static string BenchmarkTitle;

	// Token: 0x04002CD1 RID: 11473
	public static string BenchmarkSubtitle;

	// Token: 0x04002CD2 RID: 11474
	public TextMeshProUGUI PerformanceText;

	// Token: 0x04002CD3 RID: 11475
	public TextMeshProUGUI SystemInfoText;

	// Token: 0x04002CD4 RID: 11476
	private StringBuilder sb = new StringBuilder();

	// Token: 0x04002CD5 RID: 11477
	private RealTimeSince timeSinceUpdated;
}
