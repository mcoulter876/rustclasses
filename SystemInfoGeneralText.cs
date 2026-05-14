using System;
using System.Text;
using ConVar;
using Rust;
using TMPro;
using UnityEngine;

// Token: 0x020006D5 RID: 1749
public class SystemInfoGeneralText : MonoBehaviour
{
	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x060042E7 RID: 17127 RVA: 0x00192880 File Offset: 0x00190A80
	public static string currentInfo
	{
		get
		{
			global::BaseGameMode.GetActiveGameMode(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("System");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tName: ");
			stringBuilder.Append(SystemInfo.deviceName);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tOS:   ");
			stringBuilder.Append(SystemInfo.operatingSystem);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("CPU");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tModel:  ");
			stringBuilder.Append(SystemInfo.processorType);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tCores:  ");
			stringBuilder.Append(SystemInfo.processorCount);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory: ");
			stringBuilder.Append(SystemInfo.systemMemorySize);
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("GPU");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tModel:  ");
			stringBuilder.Append(SystemInfo.graphicsDeviceName);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tAPI:    ");
			stringBuilder.Append(SystemInfo.graphicsDeviceVersion);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory: ");
			stringBuilder.Append(SystemInfo.graphicsMemorySize);
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tSM:     ");
			stringBuilder.Append(SystemInfo.graphicsShaderLevel);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("Process");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory:   ");
			stringBuilder.Append(global::SystemInfoEx.systemMemoryUsed);
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("Mono");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tCollects: ");
			stringBuilder.Append(Rust.GC.CollectionCount());
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory:   ");
			stringBuilder.Append(Rust.GC.GetTotalMemory());
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			if (global::World.Seed > 0U && global::World.Size > 0U)
			{
				stringBuilder.Append("World");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tSeed:        ");
				if (!ConVar.Server.mapenabled || ConVar.Server.fogofwar)
				{
					stringBuilder.Append("?");
				}
				else
				{
					stringBuilder.Append(global::World.Seed);
				}
				stringBuilder.AppendLine();
				stringBuilder.Append("\tSize:        ");
				stringBuilder.Append(global::SystemInfoGeneralText.KM2(global::World.Size));
				stringBuilder.Append(" km²");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tHeightmap:   ");
				stringBuilder.Append(global::SystemInfoGeneralText.MB(global::TerrainMeta.HeightMap ? global::TerrainMeta.HeightMap.GetMemoryUsage() : 0L));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tWatermap:    ");
				stringBuilder.Append(global::SystemInfoGeneralText.MB(global::TerrainMeta.WaterMap ? global::TerrainMeta.WaterMap.GetMemoryUsage() : 0L));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tSplatmap:    ");
				stringBuilder.Append(global::SystemInfoGeneralText.MB(global::TerrainMeta.SplatMap ? global::TerrainMeta.SplatMap.GetMemoryUsage() : 0L));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tBiomemap:    ");
				stringBuilder.Append(global::SystemInfoGeneralText.MB(global::TerrainMeta.BiomeMap ? global::TerrainMeta.BiomeMap.GetMemoryUsage() : 0L));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tTopologymap: ");
				stringBuilder.Append(global::SystemInfoGeneralText.MB(global::TerrainMeta.TopologyMap ? global::TerrainMeta.TopologyMap.GetMemoryUsage() : 0L));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tAlphamap:    ");
				stringBuilder.Append(global::SystemInfoGeneralText.MB(global::TerrainMeta.AlphaMap ? global::TerrainMeta.AlphaMap.GetMemoryUsage() : 0L));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine();
			if (!string.IsNullOrEmpty(global::World.Checksum))
			{
				stringBuilder.AppendLine("Checksum");
				stringBuilder.Append('\t');
				stringBuilder.AppendLine(global::World.Checksum);
			}
			return stringBuilder.ToString();
		}
	}

	// Token: 0x060042E8 RID: 17128 RVA: 0x00192D30 File Offset: 0x00190F30
	protected void Update()
	{
		this.text.text = global::SystemInfoGeneralText.currentInfo;
	}

	// Token: 0x060042E9 RID: 17129 RVA: 0x00192D44 File Offset: 0x00190F44
	private static long MB(long bytes)
	{
		return bytes / 1048576L;
	}

	// Token: 0x060042EA RID: 17130 RVA: 0x00192D50 File Offset: 0x00190F50
	private static long MB(ulong bytes)
	{
		return global::SystemInfoGeneralText.MB((long)bytes);
	}

	// Token: 0x060042EB RID: 17131 RVA: 0x00192D58 File Offset: 0x00190F58
	private static int KM2(float meters)
	{
		return Mathf.RoundToInt(meters * meters * 1E-06f);
	}

	// Token: 0x04002FD9 RID: 12249
	public TextMeshProUGUI text;
}
