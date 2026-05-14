using System;
using System.Collections.Generic;
using System.Diagnostics;
using CompanionServer.Cameras;
using Facepunch;
using Facepunch.Extend;

namespace CompanionServer
{
	// Token: 0x020013D1 RID: 5073
	public class CameraRendererManager : SingletonComponent<CameraRendererManager>
	{
		// Token: 0x06007475 RID: 29813 RVA: 0x00290628 File Offset: 0x0028E828
		protected override void OnDestroy()
		{
			base.OnDestroy();
			foreach (CompanionServer.Cameras.CameraRenderer cameraRenderer in this._renderers)
			{
				cameraRenderer.Reset();
			}
			this._renderers.Clear();
			CompanionServer.Cameras.CameraRenderTask.FreeCachedSamplePositions();
			while (this._taskPool.Count > 0)
			{
				this._taskPool.Pop().Dispose();
			}
		}

		// Token: 0x06007476 RID: 29814 RVA: 0x002906B0 File Offset: 0x0028E8B0
		public void StartRendering(global::IRemoteControllable rc)
		{
			if (rc == null || rc.IsUnityNull<global::IRemoteControllable>())
			{
				throw new ArgumentNullException("rc");
			}
			if (this._renderers.FindWith((CompanionServer.Cameras.CameraRenderer r) => r.rc, rc, null) == null)
			{
				CompanionServer.Cameras.CameraRenderer cameraRenderer = Pool.Get<CompanionServer.Cameras.CameraRenderer>();
				this._renderers.Add(cameraRenderer);
				cameraRenderer.Init(rc);
			}
		}

		// Token: 0x06007477 RID: 29815 RVA: 0x0029071C File Offset: 0x0028E91C
		public void Tick()
		{
			if (!CompanionServer.Cameras.CameraRenderer.enabled)
			{
				return;
			}
			this.DispatchRenderers();
			this.CompleteRenderers();
			this.CleanupRenderers();
		}

		// Token: 0x06007478 RID: 29816 RVA: 0x00290738 File Offset: 0x0028E938
		public CompanionServer.Cameras.CameraRenderTask BorrowTask()
		{
			if (this._taskPool.Count > 0)
			{
				this._tasksTaken++;
				return this._taskPool.Pop();
			}
			this._tasksCreated++;
			return new CompanionServer.Cameras.CameraRenderTask();
		}

		// Token: 0x06007479 RID: 29817 RVA: 0x00290778 File Offset: 0x0028E978
		public void ReturnTask(ref CompanionServer.Cameras.CameraRenderTask task)
		{
			if (task == null)
			{
				return;
			}
			task.Reset();
			this._tasksReturned++;
			this._taskPool.Push(task);
			task = null;
		}

		// Token: 0x0600747A RID: 29818 RVA: 0x002907A4 File Offset: 0x0028E9A4
		[ServerVar]
		public static void pool_stats(ConsoleSystem.Arg arg)
		{
			CameraRendererManager instance = SingletonComponent<CameraRendererManager>.Instance;
			if (instance == null)
			{
				arg.ReplyWith("Camera renderer manager is null!");
				return;
			}
			arg.ReplyWith(string.Format("Active renderers: {0}\nTasks in pool: {1}\nTasks taken: {2}\nTasks returned: {3}\nTasks created: {4}", new object[]
			{
				instance._renderers.Count,
				instance._taskPool.Count,
				instance._tasksTaken,
				instance._tasksReturned,
				instance._tasksCreated
			}));
		}

		// Token: 0x0600747B RID: 29819 RVA: 0x00290834 File Offset: 0x0028EA34
		private void DispatchRenderers()
		{
			List<CompanionServer.Cameras.CameraRenderer> list = Pool.Get<List<CompanionServer.Cameras.CameraRenderer>>();
			int count = this._renderers.Count;
			for (int i = 0; i < count; i++)
			{
				if (this._renderIndex >= count)
				{
					this._renderIndex = 0;
				}
				List<CompanionServer.Cameras.CameraRenderer> renderers = this._renderers;
				int renderIndex = this._renderIndex;
				this._renderIndex = renderIndex + 1;
				CompanionServer.Cameras.CameraRenderer cameraRenderer = renderers[renderIndex];
				if (cameraRenderer.CanRender())
				{
					list.Add(cameraRenderer);
					if (list.Count >= CompanionServer.Cameras.CameraRenderer.maxRendersPerFrame)
					{
						break;
					}
				}
			}
			if (list.Count > 0)
			{
				int maxSampleCount = CompanionServer.Cameras.CameraRenderer.maxRaysPerFrame / list.Count;
				foreach (CompanionServer.Cameras.CameraRenderer cameraRenderer2 in list)
				{
					cameraRenderer2.Render(maxSampleCount);
				}
			}
			Pool.Free<CompanionServer.Cameras.CameraRenderer>(ref list, false);
		}

		// Token: 0x0600747C RID: 29820 RVA: 0x0029090C File Offset: 0x0028EB0C
		private void CompleteRenderers()
		{
			this._stopwatch.Restart();
			int count = this._renderers.Count;
			for (int i = 0; i < count; i++)
			{
				if (this._completeIndex >= count)
				{
					this._completeIndex = 0;
				}
				List<CompanionServer.Cameras.CameraRenderer> renderers = this._renderers;
				int completeIndex = this._completeIndex;
				this._completeIndex = completeIndex + 1;
				CompanionServer.Cameras.CameraRenderer cameraRenderer = renderers[completeIndex];
				if (cameraRenderer.state == CompanionServer.Cameras.CameraRendererState.Rendering)
				{
					cameraRenderer.CompleteRender();
					if (this._stopwatch.Elapsed.TotalMilliseconds >= (double)CompanionServer.Cameras.CameraRenderer.completionFrameBudgetMs)
					{
						break;
					}
				}
			}
		}

		// Token: 0x0600747D RID: 29821 RVA: 0x00290994 File Offset: 0x0028EB94
		private void CleanupRenderers()
		{
			List<CompanionServer.Cameras.CameraRenderer> list = Pool.Get<List<CompanionServer.Cameras.CameraRenderer>>();
			foreach (CompanionServer.Cameras.CameraRenderer cameraRenderer in this._renderers)
			{
				if (cameraRenderer.state == CompanionServer.Cameras.CameraRendererState.Invalid)
				{
					list.Add(cameraRenderer);
				}
			}
			this._renderers.RemoveAll((CompanionServer.Cameras.CameraRenderer r) => r.state == CompanionServer.Cameras.CameraRendererState.Invalid);
			foreach (CompanionServer.Cameras.CameraRenderer cameraRenderer2 in list)
			{
				Pool.Free<CompanionServer.Cameras.CameraRenderer>(ref cameraRenderer2);
			}
			Pool.Free<CompanionServer.Cameras.CameraRenderer>(ref list, false);
		}

		// Token: 0x04006DE9 RID: 28137
		private readonly Stack<CompanionServer.Cameras.CameraRenderTask> _taskPool = new Stack<CompanionServer.Cameras.CameraRenderTask>();

		// Token: 0x04006DEA RID: 28138
		private int _tasksTaken;

		// Token: 0x04006DEB RID: 28139
		private int _tasksReturned;

		// Token: 0x04006DEC RID: 28140
		private int _tasksCreated;

		// Token: 0x04006DED RID: 28141
		private readonly Stopwatch _stopwatch = new Stopwatch();

		// Token: 0x04006DEE RID: 28142
		private readonly List<CompanionServer.Cameras.CameraRenderer> _renderers = new List<CompanionServer.Cameras.CameraRenderer>();

		// Token: 0x04006DEF RID: 28143
		private int _renderIndex;

		// Token: 0x04006DF0 RID: 28144
		private int _completeIndex;
	}
}
