using System;
using System.Collections.Generic;
using Facepunch.Math;
using UnityEngine;

namespace Facepunch
{
	// Token: 0x020015C4 RID: 5572
	public static class Output
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06007BFD RID: 31741 RVA: 0x002BC23C File Offset: 0x002BA43C
		// (remove) Token: 0x06007BFE RID: 31742 RVA: 0x002BC270 File Offset: 0x002BA470
		public static event Action<string, string, LogType> OnMessage;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06007BFF RID: 31743 RVA: 0x002BC2A4 File Offset: 0x002BA4A4
		// (remove) Token: 0x06007C00 RID: 31744 RVA: 0x002BC2D8 File Offset: 0x002BA4D8
		public static event Action<string, string, LogType> OnPostMessage;

		// Token: 0x06007C01 RID: 31745 RVA: 0x002BC30C File Offset: 0x002BA50C
		public static void Install()
		{
			if (Output.installed)
			{
				return;
			}
			Application.logMessageReceived += Output.LogHandler;
			Output.installed = true;
		}

		// Token: 0x06007C02 RID: 31746 RVA: 0x002BC330 File Offset: 0x002BA530
		public static void LogHandler(string log, string stacktrace, LogType type)
		{
			if (Output.OnMessage == null && Output.OnPostMessage == null)
			{
				return;
			}
			if (log.StartsWith("Kinematic body only supports Speculative Continuous collision detection"))
			{
				return;
			}
			if (log.StartsWith("Non-convex MeshCollider with non-kinematic Rigidbody is no longer supported"))
			{
				return;
			}
			if (log.StartsWith("Too many layers used to exclude objects from lighting"))
			{
				return;
			}
			if (log.StartsWith("Skipped frame because GfxDevice"))
			{
				return;
			}
			if (log.StartsWith("Your current multi-scene setup has inconsistent Lighting"))
			{
				return;
			}
			if (log.Contains("HandleD3DDeviceLost"))
			{
				return;
			}
			if (log.Contains("ResetD3DDevice"))
			{
				return;
			}
			if (log.Contains("dev->Reset"))
			{
				return;
			}
			if (log.Contains("D3Dwindow device not lost anymore"))
			{
				return;
			}
			if (log.Contains("D3D device reset"))
			{
				return;
			}
			if (log.Contains("group < 0xfff"))
			{
				return;
			}
			if (log.Contains("Mesh can not have more than 65000 vert"))
			{
				return;
			}
			if (log.Contains("Trying to add (Layout Rebuilder for)"))
			{
				return;
			}
			if (log.Contains("Coroutine continue failure"))
			{
				return;
			}
			if (log.Contains("No texture data available to upload"))
			{
				return;
			}
			if (log.Contains("Trying to reload asset from disk that is not"))
			{
				return;
			}
			if (log.Contains("Unable to find shaders used for the terrain engine."))
			{
				return;
			}
			if (log.Contains("Canvas element contains more than 65535 vertices"))
			{
				return;
			}
			if (log.Contains("RectTransform.set_anchorMin"))
			{
				return;
			}
			if (log.Contains("FMOD failed to initialize the output device"))
			{
				return;
			}
			if (log.Contains("Cannot create FMOD::Sound"))
			{
				return;
			}
			if (log.Contains("invalid utf-16 sequence"))
			{
				return;
			}
			if (log.Contains("missing surrogate tail"))
			{
				return;
			}
			if (log.Contains("Failed to create agent because it is not close enough to the Nav"))
			{
				return;
			}
			if (log.Contains("user-provided triangle mesh descriptor is invalid"))
			{
				return;
			}
			if (log.Contains("Releasing render texture that is set as"))
			{
				return;
			}
			using (TimeWarning.New("Facepunch.Output.LogHandler", 0))
			{
				try
				{
					Action<string, string, LogType> onMessage = Output.OnMessage;
					if (onMessage != null)
					{
						onMessage(log, stacktrace, type);
					}
				}
				catch (Exception)
				{
				}
				try
				{
					Action<string, string, LogType> onPostMessage = Output.OnPostMessage;
					if (onPostMessage != null)
					{
						onPostMessage(log, stacktrace, type);
					}
				}
				catch (Exception)
				{
				}
			}
			Output.Entry item = new Output.Entry
			{
				Message = log,
				Stacktrace = stacktrace,
				Type = Output.LogTypeToString.Get(type),
				Time = Epoch.Current
			};
			Output.HistoryOutput.Enqueue(item);
			while (Output.HistoryOutput.Count > 1024)
			{
				Output.HistoryOutput.Dequeue();
			}
		}

		// Token: 0x040076EF RID: 30447
		public static bool installed = false;

		// Token: 0x040076F0 RID: 30448
		public static Queue<Output.Entry> HistoryOutput = new Queue<Output.Entry>();

		// Token: 0x040076F1 RID: 30449
		private static readonly Memoized<string, LogType> LogTypeToString = new Memoized<string, LogType>((LogType type) => type.ToString());

		// Token: 0x020015C5 RID: 5573
		public struct Entry
		{
			// Token: 0x040076F2 RID: 30450
			public string Message;

			// Token: 0x040076F3 RID: 30451
			public string Stacktrace;

			// Token: 0x040076F4 RID: 30452
			public string Type;

			// Token: 0x040076F5 RID: 30453
			public int Time;
		}
	}
}
