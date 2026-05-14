using System;
using System.IO;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001754 RID: 5972
	[ConsoleSystem.Factory("data")]
	public class Data : ConsoleSystem
	{
		// Token: 0x060089F4 RID: 35316 RVA: 0x00314F08 File Offset: 0x00313108
		[ClientVar]
		[ServerVar]
		public static void export(ConsoleSystem.Arg args)
		{
			string @string = args.GetString(0, "none");
			string text = Path.Combine(Application.persistentDataPath, @string + ".raw");
			if (!(@string == "splatmap"))
			{
				if (!(@string == "heightmap"))
				{
					if (!(@string == "biomemap"))
					{
						if (!(@string == "topologymap"))
						{
							if (!(@string == "alphamap"))
							{
								if (!(@string == "watermap"))
								{
									args.ReplyWith("Unknown export source: " + @string);
									return;
								}
								if (global::TerrainMeta.WaterMap)
								{
									global::RawWriter.Write(global::TerrainMeta.WaterMap.ToEnumerable(), text);
								}
							}
							else if (global::TerrainMeta.AlphaMap)
							{
								global::RawWriter.Write(global::TerrainMeta.AlphaMap.ToEnumerable(), text);
							}
						}
						else if (global::TerrainMeta.TopologyMap)
						{
							global::RawWriter.Write(global::TerrainMeta.TopologyMap.ToEnumerable(), text);
						}
					}
					else if (global::TerrainMeta.BiomeMap)
					{
						global::RawWriter.Write(global::TerrainMeta.BiomeMap.ToEnumerable(), text);
					}
				}
				else if (global::TerrainMeta.HeightMap)
				{
					global::RawWriter.Write(global::TerrainMeta.HeightMap.ToEnumerable(), text);
				}
			}
			else if (global::TerrainMeta.SplatMap)
			{
				global::RawWriter.Write(global::TerrainMeta.SplatMap.ToEnumerable(), text);
			}
			args.ReplyWith("Export written to " + text);
		}
	}
}
