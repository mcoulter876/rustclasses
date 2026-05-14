using System;

namespace UnityEngine
{
	// Token: 0x020014DE RID: 5342
	public class DDraw : MonoBehaviour
	{
		// Token: 0x060077DA RID: 30682 RVA: 0x002A3064 File Offset: 0x002A1264
		public static void BroadcastArrow(Vector3 start, Vector3 end, Color color, float duration = 10f, float headSize = 0.5f, bool distanceFade = true, bool zTest = true)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.arrow", new object[]
					{
						duration,
						color,
						start,
						end,
						headSize,
						distanceFade,
						zTest
					});
				}
			}
		}

		// Token: 0x060077DB RID: 30683 RVA: 0x002A3114 File Offset: 0x002A1314
		public static void BroadcastLine(Vector3 start, Vector3 end, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.line", new object[]
					{
						duration,
						color,
						start,
						end,
						distanceFade,
						zTest
					});
				}
			}
		}

		// Token: 0x060077DC RID: 30684 RVA: 0x002A31BC File Offset: 0x002A13BC
		public static void BroadcastSphere(Vector3 pos, float radius, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.sphere", new object[]
					{
						duration,
						color,
						pos,
						radius,
						distanceFade,
						zTest
					});
				}
			}
		}

		// Token: 0x060077DD RID: 30685 RVA: 0x002A3264 File Offset: 0x002A1464
		public static void BroadcastText(Vector3 pos, string text, Color color, float duration = 10f, bool distanceFade = true, bool zTest = false)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.text", new object[]
					{
						duration,
						color,
						pos,
						text,
						distanceFade,
						zTest
					});
				}
			}
		}

		// Token: 0x060077DE RID: 30686 RVA: 0x002A3304 File Offset: 0x002A1504
		public static void BroadcastCapsule(Vector3 pos, Vector3 rot, float radius, float height, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.capsule", new object[]
					{
						duration,
						color,
						pos,
						rot,
						radius,
						height,
						distanceFade,
						zTest
					});
				}
			}
		}

		// Token: 0x060077DF RID: 30687 RVA: 0x002A33C0 File Offset: 0x002A15C0
		public static void BroadcastBox(Vector3 pos, Vector3 size, Vector3 rot, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.box", new object[]
					{
						duration,
						color,
						pos,
						string.Format("{0} {1} {2}", size.x, size.y, size.z),
						rot,
						distanceFade,
						zTest
					});
				}
			}
		}

		// Token: 0x060077E0 RID: 30688 RVA: 0x002A34A0 File Offset: 0x002A16A0
		public static void BroadcastBounds(Bounds bounds, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			DDraw.BroadcastBox(bounds.center, bounds.size, Vector3.zero, color, duration, distanceFade, zTest);
		}

		// Token: 0x060077E1 RID: 30689 RVA: 0x002A34C0 File Offset: 0x002A16C0
		public static void BroadcastClear()
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null) && basePlayer.IsConnected)
				{
					basePlayer.SendConsoleCommand("ddraw.clear", Array.Empty<object>());
				}
			}
		}

		// Token: 0x060077E2 RID: 30690 RVA: 0x002A352C File Offset: 0x002A172C
		public static void Arrow(global::BasePlayer player, Vector3 start, Vector3 end, Color color, float duration = 10f, float headSize = 0.5f, bool distanceFade = true, bool zTest = true)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.arrow", new object[]
			{
				duration,
				color,
				start,
				end,
				headSize,
				distanceFade,
				zTest
			});
		}

		// Token: 0x060077E3 RID: 30691 RVA: 0x002A35A0 File Offset: 0x002A17A0
		public static void Line(global::BasePlayer player, Vector3 start, Vector3 end, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.line", new object[]
			{
				duration,
				color,
				start,
				end,
				distanceFade,
				zTest
			});
		}

		// Token: 0x060077E4 RID: 30692 RVA: 0x002A360C File Offset: 0x002A180C
		public static void Sphere(global::BasePlayer player, Vector3 pos, float radius, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.sphere", new object[]
			{
				duration,
				color,
				pos,
				radius,
				distanceFade,
				zTest
			});
		}

		// Token: 0x060077E5 RID: 30693 RVA: 0x002A3678 File Offset: 0x002A1878
		public static void Text(global::BasePlayer player, Vector3 pos, string text, Color color, float duration = 10f, bool distanceFade = true, bool zTest = false)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.text", new object[]
			{
				duration,
				color,
				pos,
				text,
				distanceFade,
				zTest
			});
		}

		// Token: 0x060077E6 RID: 30694 RVA: 0x002A36DC File Offset: 0x002A18DC
		public static void Capsule(global::BasePlayer player, Vector3 pos, Vector3 rot, float radius, float height, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.capsule", new object[]
			{
				duration,
				color,
				pos,
				rot,
				radius,
				height,
				distanceFade,
				zTest
			});
		}

		// Token: 0x060077E7 RID: 30695 RVA: 0x002A375C File Offset: 0x002A195C
		public static void Bounds(global::BasePlayer player, Bounds bounds, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			DDraw.Box(player, bounds.center, bounds.size, Vector3.zero, color, duration, distanceFade, zTest);
		}

		// Token: 0x060077E8 RID: 30696 RVA: 0x002A3780 File Offset: 0x002A1980
		public static void Box(global::BasePlayer player, Vector3 pos, Vector3 size, Vector3 rot, Color color, float duration = 10f, bool distanceFade = true, bool zTest = true)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.box", new object[]
			{
				duration,
				color,
				pos,
				string.Format("{0} {1} {2}", size.x, size.y, size.z),
				rot,
				distanceFade,
				zTest
			});
		}

		// Token: 0x060077E9 RID: 30697 RVA: 0x002A3818 File Offset: 0x002A1A18
		public static void Clear(global::BasePlayer player)
		{
			if (player == null || !player.IsConnected)
			{
				return;
			}
			player.SendConsoleCommand("ddraw.clear", Array.Empty<object>());
		}
	}
}
