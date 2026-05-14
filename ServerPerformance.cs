using System;
using System.IO;
using System.Linq;
using Facepunch;
using Rust;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x02000F9C RID: 3996
public class ServerPerformance : global::BaseMonoBehaviour
{
	// Token: 0x060068ED RID: 26861 RVA: 0x00263598 File Offset: 0x00261798
	private void Start()
	{
		if (!Profiler.supported)
		{
			return;
		}
		if (!CommandLine.HasSwitch("-perf"))
		{
			return;
		}
		this.fileName = "perfdata." + DateTime.Now.ToString() + ".txt";
		this.fileName = this.fileName.Replace('\\', '-');
		this.fileName = this.fileName.Replace('/', '-');
		this.fileName = this.fileName.Replace(' ', '_');
		this.fileName = this.fileName.Replace(':', '.');
		this.lastFrame = Time.frameCount;
		File.WriteAllText(this.fileName, "MemMono,MemUnity,Frame,PlayerCount,Sleepers,CollidersDisabled,BehavioursDisabled,GameObjects,Colliders,RigidBodies,BuildingBlocks,nwSend,nwRcv,cnInit,cnApp,cnRej,deaths,spawns,poschange\r\n");
		base.InvokeRepeating(new Action(this.WriteLine), 1f, 60f);
	}

	// Token: 0x060068EE RID: 26862 RVA: 0x00263668 File Offset: 0x00261868
	private void WriteLine()
	{
		Rust.GC.Collect();
		uint monoUsedSize = Profiler.GetMonoUsedSize();
		uint usedHeapSize = Profiler.usedHeapSize;
		int count = global::BasePlayer.activePlayerList.Count;
		int count2 = global::BasePlayer.sleepingPlayerList.Count;
		int num = UnityEngine.Object.FindObjectsOfType<GameObject>().Length;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = Time.frameCount - this.lastFrame;
		File.AppendAllText(this.fileName, string.Concat(new string[]
		{
			monoUsedSize.ToString(),
			",",
			usedHeapSize.ToString(),
			",",
			num7.ToString(),
			",",
			count.ToString(),
			",",
			count2.ToString(),
			",",
			global::NetworkSleep.totalCollidersDisabled.ToString(),
			",",
			global::NetworkSleep.totalBehavioursDisabled.ToString(),
			",",
			num.ToString(),
			",",
			UnityEngine.Object.FindObjectsOfType<Collider>().Length.ToString(),
			",",
			UnityEngine.Object.FindObjectsOfType<Rigidbody>().Length.ToString(),
			",",
			UnityEngine.Object.FindObjectsOfType<global::BuildingBlock>().Length.ToString(),
			",",
			num2.ToString(),
			",",
			num3.ToString(),
			",",
			num4.ToString(),
			",",
			num5.ToString(),
			",",
			num6.ToString(),
			",",
			global::ServerPerformance.deaths.ToString(),
			",",
			global::ServerPerformance.spawns.ToString(),
			",",
			global::ServerPerformance.position_changes.ToString(),
			"\r\n"
		}));
		this.lastFrame = Time.frameCount;
		global::ServerPerformance.deaths = 0UL;
		global::ServerPerformance.spawns = 0UL;
		global::ServerPerformance.position_changes = 0UL;
	}

	// Token: 0x060068EF RID: 26863 RVA: 0x00263898 File Offset: 0x00261A98
	public static void DoReport()
	{
		string text = "report." + DateTime.Now.ToString() + ".txt";
		text = text.Replace('\\', '-');
		text = text.Replace('/', '-');
		text = text.Replace(' ', '_');
		text = text.Replace(':', '.');
		File.WriteAllText(text, "Report Generated " + DateTime.Now.ToString() + "\r\n");
		string filename = text;
		string title = "All Objects";
		UnityEngine.Object[] objects = UnityEngine.Object.FindObjectsOfType<Transform>();
		global::ServerPerformance.ComponentReport(filename, title, objects);
		string filename2 = text;
		string title2 = "Entities";
		objects = UnityEngine.Object.FindObjectsOfType<global::BaseEntity>();
		global::ServerPerformance.ComponentReport(filename2, title2, objects);
		string filename3 = text;
		string title3 = "Rigidbodies";
		objects = UnityEngine.Object.FindObjectsOfType<Rigidbody>();
		global::ServerPerformance.ComponentReport(filename3, title3, objects);
		string filename4 = text;
		string title4 = "Disabled Colliders";
		objects = (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
		where !x.enabled
		select x).ToArray<Collider>();
		global::ServerPerformance.ComponentReport(filename4, title4, objects);
		string filename5 = text;
		string title5 = "Enabled Colliders";
		objects = (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
		where x.enabled
		select x).ToArray<Collider>();
		global::ServerPerformance.ComponentReport(filename5, title5, objects);
		if (SingletonComponent<global::SpawnHandler>.Instance)
		{
			SingletonComponent<global::SpawnHandler>.Instance.DumpReport(text);
		}
	}

	// Token: 0x060068F0 RID: 26864 RVA: 0x002639D4 File Offset: 0x00261BD4
	public static string WorkoutPrefabName(GameObject obj)
	{
		if (obj == null)
		{
			return "null";
		}
		string str = obj.activeSelf ? "" : " (inactive)";
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity)
		{
			return baseEntity.PrefabName + str;
		}
		return obj.name + str;
	}

	// Token: 0x060068F1 RID: 26865 RVA: 0x00263A30 File Offset: 0x00261C30
	public static void ComponentReport(string filename, string Title, UnityEngine.Object[] objects)
	{
		File.AppendAllText(filename, "\r\n\r\n" + Title + ":\r\n\r\n");
		foreach (IGrouping<string, UnityEngine.Object> source in from x in objects
		group x by global::ServerPerformance.WorkoutPrefabName((x as Component).gameObject) into x
		orderby x.Count<UnityEngine.Object>() descending
		select x)
		{
			File.AppendAllText(filename, string.Concat(new string[]
			{
				"\t",
				global::ServerPerformance.WorkoutPrefabName((source.ElementAt(0) as Component).gameObject),
				" - ",
				source.Count<UnityEngine.Object>().ToString(),
				"\r\n"
			}));
		}
		File.AppendAllText(filename, "\r\nTotal: " + objects.Count<UnityEngine.Object>().ToString() + "\r\n\r\n\r\n");
	}

	// Token: 0x040058D8 RID: 22744
	public static ulong deaths;

	// Token: 0x040058D9 RID: 22745
	public static ulong spawns;

	// Token: 0x040058DA RID: 22746
	public static ulong position_changes;

	// Token: 0x040058DB RID: 22747
	private string fileName;

	// Token: 0x040058DC RID: 22748
	private int lastFrame;
}
