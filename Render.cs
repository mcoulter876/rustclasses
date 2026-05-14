using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ProtoBuf;

namespace ConVar
{
	// Token: 0x020017B6 RID: 6070
	[ConsoleSystem.Factory("render")]
	public class Render : ConsoleSystem
	{
		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06008CB0 RID: 36016 RVA: 0x00323DD8 File Offset: 0x00321FD8
		public static bool IsInstancingDisabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06008CB1 RID: 36017 RVA: 0x00323DDC File Offset: 0x00321FDC
		public static bool IsInstancingEnabled
		{
			get
			{
				return !Render.IsInstancingDisabled;
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06008CB2 RID: 36018 RVA: 0x00323DE8 File Offset: 0x00321FE8
		// (set) Token: 0x06008CB3 RID: 36019 RVA: 0x00323DF0 File Offset: 0x00321FF0
		[ClientVar(Name = "show_building_blocked", Saved = true)]
		public static bool show_building_blocked_client { get; set; } = true;

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06008CB4 RID: 36020 RVA: 0x00323DF8 File Offset: 0x00321FF8
		// (set) Token: 0x06008CB5 RID: 36021 RVA: 0x00323E00 File Offset: 0x00322000
		[ClientVar(Name = "building_blocked_preview_distance", Help = "Distance from the border of building blocked to show the red preview")]
		public static float building_blocked_preview_distance { get; set; } = 100f;

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06008CB6 RID: 36022 RVA: 0x00323E08 File Offset: 0x00322008
		// (set) Token: 0x06008CB7 RID: 36023 RVA: 0x00323E10 File Offset: 0x00322010
		[ReplicatedVar]
		public static bool show_building_blocked_server { get; set; } = true;

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06008CB8 RID: 36024 RVA: 0x00323E18 File Offset: 0x00322018
		public static bool IsMultidrawEnabled
		{
			get
			{
				return Render.multidraw;
			}
		}

		// Token: 0x06008CB9 RID: 36025 RVA: 0x00323E20 File Offset: 0x00322020
		[ClientVar(Name = "print_tree_counts", ClientAdmin = true, Help = "Print off count of trees to ensure server sent them all")]
		[ServerVar]
		public static void tree_entities(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Server Trees: {0}", global::TreeManager.server.GetTreeCount()));
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008CBA RID: 36026 RVA: 0x00323E60 File Offset: 0x00322060
		[ClientVar(Name = "print_global_entities", ClientAdmin = true, Help = "Print off count of global building entities on the client")]
		[ServerVar(Name = "print_global_entities", Help = "Print off count of global building entities on the server")]
		public static void print_global_entities(ConsoleSystem.Arg arg)
		{
			if (Render.IsInstancingDisabled)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SERVER ENTITIES:");
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			foreach (GlobalEntityData globalEntityData in global::GlobalNetworkHandler.server.serverData.Values)
			{
				int num;
				dictionary.TryGetValue(globalEntityData.prefabId, out num);
				dictionary[globalEntityData.prefabId] = num + 1;
			}
			foreach (KeyValuePair<uint, int> keyValuePair in (from x in dictionary
			orderby x.Value descending
			select x).ToArray<KeyValuePair<uint, int>>())
			{
				stringBuilder.AppendLine(string.Format("{0} - {1}", global::StringPool.Get(keyValuePair.Key), keyValuePair.Value));
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008CBB RID: 36027 RVA: 0x00323F74 File Offset: 0x00322174
		private static void global_entities_client(StringBuilder builder)
		{
			bool isInstancingDisabled = Render.IsInstancingDisabled;
		}

		// Token: 0x06008CBC RID: 36028 RVA: 0x00323F7C File Offset: 0x0032217C
		[ClientVar(Name = "print_instanced_debug", Help = "Print off array size and memory usage to ensure no memory leaks & debug rendering system")]
		public static void instanced_memory_usage(ConsoleSystem.Arg arg)
		{
			bool isInstancingDisabled = Render.IsInstancingDisabled;
		}

		// Token: 0x06008CBD RID: 36029 RVA: 0x00323F84 File Offset: 0x00322184
		[ClientVar(ClientAdmin = true, Help = "Spawn (default 50k) prefabs spread across the map to quickly test instanced rendering system in isolation")]
		public static void test_instancing_culling(ConsoleSystem.Arg arg)
		{
			bool isInstancingDisabled = Render.IsInstancingDisabled;
		}

		// Token: 0x06008CBE RID: 36030 RVA: 0x00323F8C File Offset: 0x0032218C
		[ClientVar(Name = "print_instanced_renderers", ClientAdmin = true, Help = "Print off number of each mesh inside instanced rendering system (including outside of render range)")]
		public static void instanced_renderers_debug(ConsoleSystem.Arg arg)
		{
			bool isInstancingDisabled = Render.IsInstancingDisabled;
		}

		// Token: 0x06008CBF RID: 36031 RVA: 0x00323F94 File Offset: 0x00322194
		[ClientVar(Name = "print_instanced_cell", ClientAdmin = true, Help = "Print number of meshes inside a single grid")]
		public static void print_instanced_grid(ConsoleSystem.Arg arg)
		{
			bool isInstancingDisabled = Render.IsInstancingDisabled;
		}

		// Token: 0x06008CC0 RID: 36032 RVA: 0x00323F9C File Offset: 0x0032219C
		[ClientVar(Name = "expand_instancing", ClientAdmin = true)]
		public static void expand_instancing(ConsoleSystem.Arg arg)
		{
			bool isInstancingDisabled = Render.IsInstancingDisabled;
		}

		// Token: 0x040086A6 RID: 34470
		public static bool use_normal_rendering = false;

		// Token: 0x040086AA RID: 34474
		[ClientVar(Saved = true, Help = "0 = off, 1 = on (must restart client for changes to take effect)")]
		public static int instanced_rendering = 0;

		// Token: 0x040086AB RID: 34475
		[ClientVar(ClientAdmin = true, Help = "Developer command to toggle instanced rendering at runtime to measure performance impact")]
		public static bool instanced_toggle_all = true;

		// Token: 0x040086AC RID: 34476
		[ClientVar(ClientAdmin = true, Help = "Toggle rendering of cliffs on / off")]
		public static bool instanced_toggle_cliffs = true;

		// Token: 0x040086AD RID: 34477
		[ClientVar(ClientAdmin = true, Help = "Toggle rendering of buildings on / off")]
		public static bool instanced_toggle_buildings = true;

		// Token: 0x040086AE RID: 34478
		[ClientVar(ClientAdmin = true, Help = "Toggle rendering of uncategorized meshes on / off")]
		public static bool instanced_toggle_other = true;

		// Token: 0x040086AF RID: 34479
		[ClientVar(ClientAdmin = true, Help = "Allow unity to batch together multiple draw calls")]
		public static bool multidraw = true;

		// Token: 0x040086B0 RID: 34480
		[ClientVar(ClientAdmin = true, Help = "0 = CPU, 1 = GPU")]
		public static int upload_multidraw_meshes_mode = 0;

		// Token: 0x040086B1 RID: 34481
		[ClientVar(ClientAdmin = true)]
		public static bool render_shadows = true;

		// Token: 0x040086B2 RID: 34482
		[ClientVar(Help = "Whether to call ComputeBuffer.SetData immediately or at the end of the frame")]
		public static bool computebuffer_setdata_immediate = true;

		// Token: 0x040086B3 RID: 34483
		[ClientVar(ClientAdmin = true, Help = "Set the amount of instanced renderers to show for debugging")]
		public static int max_renderers = 0;

		// Token: 0x040086B4 RID: 34484
		[ClientVar(Saved = true, Help = "Max distance for instanced rendering, can be higher than normal render distance")]
		public static float instancing_render_distance = 1000f;
	}
}
