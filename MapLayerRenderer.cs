using System;
using System.Collections.Generic;
using System.Linq;
using Network;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020010C4 RID: 4292
public class MapLayerRenderer : SingletonComponent<global::MapLayerRenderer>
{
	// Token: 0x06006B4B RID: 27467 RVA: 0x0026BC84 File Offset: 0x00269E84
	public void Render(global::MapLayer layer)
	{
		if (layer < global::MapLayer.TrainTunnels)
		{
			return;
		}
		if (layer == global::MapLayer.Dungeons)
		{
			this.RenderDungeonsLayer();
			return;
		}
		global::MapLayer? currentlyRenderedLayer = this._currentlyRenderedLayer;
		if (layer == currentlyRenderedLayer.GetValueOrDefault() & currentlyRenderedLayer != null)
		{
			return;
		}
		this._currentlyRenderedLayer = new global::MapLayer?(layer);
		if (layer == global::MapLayer.TrainTunnels)
		{
			this.RenderTrainLayer();
			return;
		}
		if (layer >= global::MapLayer.Underwater1 && layer <= global::MapLayer.Underwater8)
		{
			this.RenderUnderwaterLabs(layer - global::MapLayer.Underwater1);
		}
	}

	// Token: 0x06006B4C RID: 27468 RVA: 0x0026BCE8 File Offset: 0x00269EE8
	private void RenderImpl(CommandBuffer cb)
	{
		double num = global::World.Size * 1.5;
		this.renderCamera.orthographicSize = (float)num / 2f;
		this.renderCamera.RemoveAllCommandBuffers();
		this.renderCamera.AddCommandBuffer(this.cameraEvent, cb);
		this.renderCamera.Render();
		this.renderCamera.RemoveAllCommandBuffers();
	}

	// Token: 0x06006B4D RID: 27469 RVA: 0x0026BD50 File Offset: 0x00269F50
	public static global::MapLayerRenderer GetOrCreate()
	{
		if (SingletonComponent<global::MapLayerRenderer>.Instance != null)
		{
			return SingletonComponent<global::MapLayerRenderer>.Instance;
		}
		return global::GameManager.server.CreatePrefab("assets/prefabs/engine/maplayerrenderer.prefab", Vector3.zero, Quaternion.identity, true).GetComponent<global::MapLayerRenderer>();
	}

	// Token: 0x06006B4E RID: 27470 RVA: 0x0026BD84 File Offset: 0x00269F84
	private void RenderDungeonsLayer()
	{
		global::ProceduralDynamicDungeon proceduralDynamicDungeon = global::MapLayerRenderer.FindDungeon(global::MainCamera.isValid ? global::MainCamera.position : Vector3.zero, 200f);
		global::MapLayer? currentlyRenderedLayer = this._currentlyRenderedLayer;
		global::MapLayer mapLayer = global::MapLayer.Dungeons;
		if (currentlyRenderedLayer.GetValueOrDefault() == mapLayer & currentlyRenderedLayer != null)
		{
			NetworkableId? currentlyRenderedDungeon = this._currentlyRenderedDungeon;
			NetworkableId? networkableId;
			if (proceduralDynamicDungeon == null)
			{
				networkableId = null;
			}
			else
			{
				Networkable net = proceduralDynamicDungeon.net;
				networkableId = ((net != null) ? new NetworkableId?(net.ID) : null);
			}
			if (currentlyRenderedDungeon == networkableId)
			{
				return;
			}
		}
		this._currentlyRenderedLayer = new global::MapLayer?(global::MapLayer.Dungeons);
		NetworkableId? currentlyRenderedDungeon2;
		if (proceduralDynamicDungeon == null)
		{
			currentlyRenderedDungeon2 = null;
		}
		else
		{
			Networkable net2 = proceduralDynamicDungeon.net;
			currentlyRenderedDungeon2 = ((net2 != null) ? new NetworkableId?(net2.ID) : null);
		}
		this._currentlyRenderedDungeon = currentlyRenderedDungeon2;
		using (CommandBuffer commandBuffer = this.BuildCommandBufferDungeons(proceduralDynamicDungeon))
		{
			this.RenderImpl(commandBuffer);
		}
	}

	// Token: 0x06006B4F RID: 27471 RVA: 0x0026BEAC File Offset: 0x0026A0AC
	private CommandBuffer BuildCommandBufferDungeons(global::ProceduralDynamicDungeon closest)
	{
		CommandBuffer commandBuffer = new CommandBuffer
		{
			name = "DungeonsLayer Render"
		};
		if (closest != null && closest.spawnedCells != null)
		{
			Matrix4x4 lhs = Matrix4x4.Translate(closest.mapOffset);
			foreach (global::ProceduralDungeonCell proceduralDungeonCell in closest.spawnedCells)
			{
				if (!(proceduralDungeonCell == null) && proceduralDungeonCell.mapRendererLods != null && proceduralDungeonCell.mapRendererLods.Length != 0)
				{
					foreach (global::RendererLOD rendererLOD in proceduralDungeonCell.mapRendererLods)
					{
						if (!(rendererLOD == null))
						{
							Matrix4x4 rhs;
							Mesh finalLodMesh = rendererLOD.GetFinalLodMesh(out rhs);
							if (!(finalLodMesh == null))
							{
								int subMeshCount = finalLodMesh.subMeshCount;
								Matrix4x4 matrix = lhs * rhs;
								for (int j = 0; j < subMeshCount; j++)
								{
									commandBuffer.DrawMesh(finalLodMesh, matrix, this.renderMaterial, j);
								}
							}
						}
					}
				}
			}
		}
		return commandBuffer;
	}

	// Token: 0x06006B50 RID: 27472 RVA: 0x0026BFCC File Offset: 0x0026A1CC
	public static global::ProceduralDynamicDungeon FindDungeon(Vector3 position, float maxDist = 200f)
	{
		global::ProceduralDynamicDungeon result = null;
		float num = 100000f;
		foreach (global::ProceduralDynamicDungeon proceduralDynamicDungeon in global::ProceduralDynamicDungeon.dungeons)
		{
			if (!(proceduralDynamicDungeon == null) && proceduralDynamicDungeon.isClient)
			{
				float num2 = Vector3.Distance(position, proceduralDynamicDungeon.transform.position);
				if (num2 <= maxDist && num2 <= num)
				{
					result = proceduralDynamicDungeon;
					num = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x06006B51 RID: 27473 RVA: 0x0026C054 File Offset: 0x0026A254
	private void RenderTrainLayer()
	{
		using (CommandBuffer commandBuffer = this.BuildCommandBufferTrainTunnels())
		{
			this.RenderImpl(commandBuffer);
		}
	}

	// Token: 0x06006B52 RID: 27474 RVA: 0x0026C08C File Offset: 0x0026A28C
	private CommandBuffer BuildCommandBufferTrainTunnels()
	{
		CommandBuffer commandBuffer = new CommandBuffer
		{
			name = "TrainLayer Render"
		};
		foreach (global::DungeonGridCell dungeonGridCell in global::TerrainMeta.Path.DungeonGridCells)
		{
			if (dungeonGridCell.MapRendererLods != null && dungeonGridCell.MapRendererLods.Length != 0)
			{
				global::RendererLOD[] mapRendererLods = dungeonGridCell.MapRendererLods;
				for (int i = 0; i < mapRendererLods.Length; i++)
				{
					Matrix4x4 matrix;
					Mesh finalLodMesh = mapRendererLods[i].GetFinalLodMesh(out matrix);
					if (!(finalLodMesh == null))
					{
						int subMeshCount = finalLodMesh.subMeshCount;
						for (int j = 0; j < subMeshCount; j++)
						{
							commandBuffer.DrawMesh(finalLodMesh, matrix, this.renderMaterial, j);
						}
					}
				}
			}
		}
		return commandBuffer;
	}

	// Token: 0x06006B53 RID: 27475 RVA: 0x0026C15C File Offset: 0x0026A35C
	private void RenderUnderwaterLabs(int floor)
	{
		using (CommandBuffer commandBuffer = this.BuildCommandBufferUnderwaterLabs(floor))
		{
			this.RenderImpl(commandBuffer);
		}
	}

	// Token: 0x06006B54 RID: 27476 RVA: 0x0026C194 File Offset: 0x0026A394
	public int GetUnderwaterLabFloorCount()
	{
		if (this._underwaterLabFloorCount != null)
		{
			return this._underwaterLabFloorCount.Value;
		}
		List<global::DungeonBaseInfo> dungeonBaseEntrances = global::TerrainMeta.Path.DungeonBaseEntrances;
		int value;
		if (dungeonBaseEntrances == null || dungeonBaseEntrances.Count <= 0)
		{
			value = 0;
		}
		else
		{
			value = dungeonBaseEntrances.Max((global::DungeonBaseInfo l) => l.Floors.Count);
		}
		this._underwaterLabFloorCount = new int?(value);
		if (global::MapLayerRenderer.DebugLabs && dungeonBaseEntrances != null)
		{
			Debug.Log(string.Format("Setup underwater lab: count: {0} floors: {1}", dungeonBaseEntrances.Count, this._underwaterLabFloorCount.Value));
		}
		return this._underwaterLabFloorCount.Value;
	}

	// Token: 0x06006B55 RID: 27477 RVA: 0x0026C244 File Offset: 0x0026A444
	private CommandBuffer BuildCommandBufferUnderwaterLabs(int floor)
	{
		CommandBuffer commandBuffer = new CommandBuffer
		{
			name = "UnderwaterLabLayer Render"
		};
		foreach (global::DungeonBaseInfo dungeonBaseInfo in global::TerrainMeta.Path.DungeonBaseEntrances)
		{
			if (dungeonBaseInfo.Floors.Count > floor)
			{
				foreach (global::DungeonBaseLink dungeonBaseLink in dungeonBaseInfo.Floors[floor].Links)
				{
					if (dungeonBaseLink.MapRendererLods == null || dungeonBaseLink.MapRendererLods.Length == 0)
					{
						if (global::MapLayerRenderer.DebugLabs)
						{
							Debug.Log(string.Format("{0} has no renderers", dungeonBaseLink));
						}
					}
					else
					{
						foreach (global::RendererLOD rendererLOD in dungeonBaseLink.MapRendererLods)
						{
							if (rendererLOD == null)
							{
								if (global::MapLayerRenderer.DebugLabs)
								{
									Debug.Log(string.Format("{0} has a null renderer", dungeonBaseLink));
								}
							}
							else
							{
								Matrix4x4 matrix;
								Mesh finalLodMesh = rendererLOD.GetFinalLodMesh(out matrix);
								if (!(finalLodMesh == null))
								{
									int subMeshCount = finalLodMesh.subMeshCount;
									for (int j = 0; j < subMeshCount; j++)
									{
										commandBuffer.DrawMesh(finalLodMesh, matrix, this.renderMaterial, j);
									}
								}
							}
						}
					}
				}
			}
		}
		return commandBuffer;
	}

	// Token: 0x04005F5A RID: 24410
	public Camera renderCamera;

	// Token: 0x04005F5B RID: 24411
	public CameraEvent cameraEvent;

	// Token: 0x04005F5C RID: 24412
	public Material renderMaterial;

	// Token: 0x04005F5D RID: 24413
	private global::MapLayer? _currentlyRenderedLayer;

	// Token: 0x04005F5E RID: 24414
	private NetworkableId? _currentlyRenderedDungeon;

	// Token: 0x04005F5F RID: 24415
	private int? _underwaterLabFloorCount;

	// Token: 0x04005F60 RID: 24416
	[ClientVar(ClientAdmin = true)]
	public static bool DebugLabs;
}
