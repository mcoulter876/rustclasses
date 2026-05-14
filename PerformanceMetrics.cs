using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x0200126C RID: 4716
public static class PerformanceMetrics
{
	// Token: 0x1700088F RID: 2191
	// (get) Token: 0x06006E9B RID: 28315 RVA: 0x0027500C File Offset: 0x0027320C
	// (set) Token: 0x06006E9C RID: 28316 RVA: 0x00275014 File Offset: 0x00273214
	public static global::PerformanceSamplePoint LastFrame { get; private set; }

	// Token: 0x17000890 RID: 2192
	// (get) Token: 0x06006E9D RID: 28317 RVA: 0x0027501C File Offset: 0x0027321C
	// (set) Token: 0x06006E9E RID: 28318 RVA: 0x00275024 File Offset: 0x00273224
	public static global::PerformanceSamplePoint PerformancePerSecond { get; set; }

	// Token: 0x06006E9F RID: 28319 RVA: 0x0027502C File Offset: 0x0027322C
	public static void Setup()
	{
		Application.onBeforeRender += delegate()
		{
			Action onBeforeRender = global::PerformanceMetrics.OnBeforeRender;
			if (onBeforeRender == null)
			{
				return;
			}
			onBeforeRender();
		};
		global::PerformanceMetrics.AddStopwatch(global::PerformanceSample.PreCull, ref global::PerformanceMetrics.OnBeforeRender, ref global::CameraUpdateHook.RustCamera_PreRender);
		global::PerformanceMetrics.AddStopwatch(global::PerformanceSample.Update, ref global::PreUpdateHook.OnUpdate, ref global::PostUpdateHook.OnUpdate);
		global::PerformanceMetrics.AddStopwatch(global::PerformanceSample.LateUpdate, ref global::PreUpdateHook.OnLateUpdate, ref global::PostUpdateHook.OnLateUpdate);
		global::PerformanceMetrics.AddStopwatch(global::PerformanceSample.Render, ref global::CameraUpdateHook.PreRender, ref global::CameraUpdateHook.PostRender);
		global::PerformanceMetrics.AddStopwatch(global::PerformanceSample.FixedUpdate, ref global::PreUpdateHook.OnFixedUpdate, ref global::PostUpdateHook.OnFixedUpdate);
		global::PerformanceMetrics.AddStopwatch(global::PerformanceSample.PhysicsUpdate, ref global::PostUpdateHook.OnFixedUpdate, ref global::PreUpdateHook.PostPhysicsUpdate);
		global::PerformanceMetrics.AddCPUTimeStopwatch();
	}

	// Token: 0x06006EA0 RID: 28320 RVA: 0x002750C4 File Offset: 0x002732C4
	private static void AddCPUTimeStopwatch()
	{
		Stopwatch watch = new Stopwatch();
		global::PreUpdateHook.StartOfFrame = (Action)Delegate.Combine(global::PreUpdateHook.StartOfFrame, new Action(delegate()
		{
			global::PerformanceMetrics.PerformancePerSecond = global::PerformanceMetrics.PerformancePerSecond.Add(global::PerformanceMetrics.current);
			global::PerformanceMetrics.LastFrame = global::PerformanceMetrics.current;
			global::PerformanceMetrics.current = default(global::PerformanceSamplePoint);
			watch.Restart();
			global::PerformanceMetrics.current.CpuUpdateCount = global::PerformanceMetrics.current.CpuUpdateCount + 1;
		}));
		global::PostUpdateHook.EndOfFrame = (Action)Delegate.Combine(global::PostUpdateHook.EndOfFrame, new Action(delegate()
		{
			global::PerformanceMetrics.current.TotalCPU = global::PerformanceMetrics.current.TotalCPU + watch.Elapsed;
		}));
	}

	// Token: 0x06006EA1 RID: 28321 RVA: 0x00275124 File Offset: 0x00273324
	private static void AddStopwatch(global::PerformanceSample sample, ref Action pre, ref Action post)
	{
		Stopwatch watch = new Stopwatch();
		bool active = false;
		pre = (Action)Delegate.Combine(pre, new Action(delegate()
		{
			if (active)
			{
				return;
			}
			active = true;
			watch.Restart();
		}));
		post = (Action)Delegate.Combine(post, new Action(delegate()
		{
			if (!active)
			{
				return;
			}
			active = false;
			watch.Stop();
			switch (sample)
			{
			case global::PerformanceSample.Update:
				global::PerformanceMetrics.current.UpdateCount = global::PerformanceMetrics.current.UpdateCount + 1;
				global::PerformanceMetrics.current.Update = global::PerformanceMetrics.current.Update + watch.Elapsed;
				return;
			case global::PerformanceSample.LateUpdate:
				global::PerformanceMetrics.current.LateUpdate = global::PerformanceMetrics.current.LateUpdate + watch.Elapsed;
				return;
			case global::PerformanceSample.PreCull:
				global::PerformanceMetrics.current.PreCull = global::PerformanceMetrics.current.PreCull + watch.Elapsed;
				return;
			case global::PerformanceSample.Render:
				global::PerformanceMetrics.current.Render = global::PerformanceMetrics.current.Render + watch.Elapsed;
				global::PerformanceMetrics.current.RenderCount = global::PerformanceMetrics.current.RenderCount + 1;
				return;
			case global::PerformanceSample.FixedUpdate:
				global::PerformanceMetrics.current.FixedUpdate = global::PerformanceMetrics.current.FixedUpdate + watch.Elapsed;
				global::PerformanceMetrics.current.FixedUpdateCount = global::PerformanceMetrics.current.FixedUpdateCount + 1;
				return;
			case global::PerformanceSample.NetworkMessage:
			case global::PerformanceSample.TotalCPU:
				break;
			case global::PerformanceSample.PhysicsUpdate:
				global::PerformanceMetrics.current.PhysicsUpdate = global::PerformanceMetrics.current.PhysicsUpdate + watch.Elapsed;
				break;
			default:
				return;
			}
		}));
	}

	// Token: 0x04006811 RID: 26641
	private static global::PerformanceSamplePoint current;

	// Token: 0x04006812 RID: 26642
	private static Action OnBeforeRender;
}
