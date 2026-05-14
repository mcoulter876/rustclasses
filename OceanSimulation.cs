using System;
using System.Runtime.CompilerServices;
using OceanSimulationJobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions;

namespace Rust.Water5
{
	// Token: 0x0200180A RID: 6154
	public class OceanSimulation : IDisposable
	{
		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06008ED1 RID: 36561 RVA: 0x0032B7B4 File Offset: 0x003299B4
		public int Spectrum0
		{
			get
			{
				return this.spectrum0;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06008ED2 RID: 36562 RVA: 0x0032B7BC File Offset: 0x003299BC
		public int Spectrum1
		{
			get
			{
				return this.spectrum1;
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06008ED3 RID: 36563 RVA: 0x0032B7C4 File Offset: 0x003299C4
		public float SpectrumBlend
		{
			get
			{
				return this.spectrumBlend;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06008ED4 RID: 36564 RVA: 0x0032B7CC File Offset: 0x003299CC
		public int Frame0
		{
			get
			{
				return this.frame0;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06008ED5 RID: 36565 RVA: 0x0032B7D4 File Offset: 0x003299D4
		public int Frame1
		{
			get
			{
				return this.frame1;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06008ED6 RID: 36566 RVA: 0x0032B7DC File Offset: 0x003299DC
		public float FrameBlend
		{
			get
			{
				return this.frameBlend;
			}
		}

		// Token: 0x06008ED7 RID: 36567 RVA: 0x0032B7E4 File Offset: 0x003299E4
		public OceanSimulation(global::OceanSettings oceanSettings)
		{
			this.oceanSettings = oceanSettings;
			OceanSimulation.oneOverOctave0Scale = 1f / oceanSettings.octaveScales[0];
			OceanSimulation.beaufortValues = new float[oceanSettings.spectrumSettings.Length];
			for (int i = 0; i < oceanSettings.spectrumSettings.Length; i++)
			{
				OceanSimulation.beaufortValues[i] = oceanSettings.spectrumSettings[i].beaufort;
			}
			this.nativeSimData = oceanSettings.LoadNativeSimData();
			this.spectrumRanges = oceanSettings.spectrumRanges;
			this.depthAttenuationFactor = oceanSettings.depthAttenuationFactor;
			this.distanceAttenuationFactor = oceanSettings.distanceAttenuationFactor;
			this._cachedBatchJob = new GetHeightBatchedJob
			{
				SimData = this.nativeSimData.AsReadOnly()
			};
			this._heightsJobIndirect = new GetHeightsJobIndirect
			{
				SimData = this.nativeSimData
			};
		}

		// Token: 0x06008ED8 RID: 36568 RVA: 0x0032B8B8 File Offset: 0x00329AB8
		public void Update(float time, float dt, float beaufort)
		{
			this.currentTime = time % 18f;
			this.deltaTime = dt;
			OceanSimulation.FindFrames(this.currentTime, out this.frame0, out this.frame1, out this.frameBlend);
			OceanSimulation.FindSpectra(beaufort, out this.spectrum0, out this.spectrum1, out this.spectrumBlend);
		}

		// Token: 0x06008ED9 RID: 36569 RVA: 0x0032B910 File Offset: 0x00329B10
		private static void FindSpectra(float beaufort, out int spectrum0, out int spectrum1, out float spectrumT)
		{
			beaufort = Mathf.Clamp(beaufort, 0f, 10f);
			spectrum0 = (spectrum1 = 0);
			spectrumT = 0f;
			for (int i = 1; i < OceanSimulation.beaufortValues.Length; i++)
			{
				float num = OceanSimulation.beaufortValues[i - 1];
				float num2 = OceanSimulation.beaufortValues[i];
				if (beaufort >= num && beaufort <= num2)
				{
					spectrum0 = i - 1;
					spectrum1 = i;
					spectrumT = math.remap(num, num2, 0f, 1f, beaufort);
					return;
				}
			}
		}

		// Token: 0x06008EDA RID: 36570 RVA: 0x0032B988 File Offset: 0x00329B88
		public static void FindFrames(float time, out int frame0, out int frame1, out float frameBlend)
		{
			frame0 = (int)math.floor(time * 4f);
			frame1 = (int)math.floor(time * 4f);
			frame1 = (frame1 + 1) % 72;
			frameBlend = math.remap((float)frame0 * 0.25f, (float)(frame0 + 1) * 0.25f, 0f, 1f, time);
		}

		// Token: 0x06008EDB RID: 36571 RVA: 0x0032B9E4 File Offset: 0x00329BE4
		public JobHandle TraceBatch(NativeList<int> indices, NativeArray<Ray> rays, NativeArray<float> maxDists, NativeArray<bool> hitResults, NativeArray<Vector3> hitPositions, JobHandle inputDeps)
		{
			float num = Mathf.Lerp(this.spectrumRanges[this.spectrum0], this.spectrumRanges[this.spectrum1], this.spectrumBlend);
			if (num <= 0.1f)
			{
				inputDeps = new SmallDisplacementPlaneTraceJob
				{
					SeaPlane = new Plane(Vector3.up, --0f),
					Indices = indices,
					Rays = rays,
					MaxDists = maxDists.AsReadOnly(),
					HitResults = hitResults,
					HitPositions = hitPositions
				}.Schedule(indices, 256, inputDeps);
				return inputDeps;
			}
			inputDeps = new OceanTraceJob
			{
				MaxDisplacement = num,
				Indices = indices,
				Rays = rays,
				MaxDists = maxDists.AsReadOnly(),
				HitResults = hitResults,
				HitPositions = hitPositions,
				OneOverOctave0Scale = OceanSimulation.oneOverOctave0Scale,
				SimData = this.nativeSimData,
				Spectrum0 = this.spectrum0,
				Spectrum1 = this.spectrum1,
				Frame0 = this.frame0,
				Frame1 = this.frame1,
				spectrumBlend = this.spectrumBlend,
				frameBlend = this.frameBlend,
				HeightMapQueryStructure = global::TerrainMeta.HeightMap.GetQueryStructure(),
				ShoreVectorQueryStructure = global::TerrainMeta.Texturing.GetShoreVectorQueryStructure(),
				distanceAttenuationFactor = this.distanceAttenuationFactor,
				depthAttenuationFactor = this.depthAttenuationFactor
			}.Schedule(indices, 256, inputDeps);
			return inputDeps;
		}

		// Token: 0x06008EDC RID: 36572 RVA: 0x0032BB78 File Offset: 0x00329D78
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Trace(Ray ray, float maxDist, out Vector3 result)
		{
			float num = Mathf.Lerp(this.spectrumRanges[this.spectrum0], this.spectrumRanges[this.spectrum1], this.spectrumBlend);
			if (num <= 0.1f)
			{
				Plane plane = new Plane(Vector3.up, --0f);
				float num2;
				if (plane.Raycast(ray, out num2) && num2 < maxDist)
				{
					result = ray.GetPoint(num2);
					return true;
				}
				result = Vector3.zero;
				return false;
			}
			else
			{
				float num3 = -num;
				Vector3 point = ray.GetPoint(maxDist);
				if (ray.origin.y > num && point.y > num)
				{
					result = Vector3.zero;
					return false;
				}
				if (ray.origin.y < num3 && point.y < num3)
				{
					result = Vector3.zero;
					return false;
				}
				Vector3 vector = ray.origin;
				Vector3 direction = ray.direction;
				float num4 = 0f;
				float num5 = 2f / (math.abs(direction.y) + 1f);
				result = vector;
				if (direction.y <= -0.99f)
				{
					result.y = this.GetHeight(vector);
					return math.lengthsq(result - vector) < maxDist * maxDist;
				}
				float num6;
				if (vector.y >= num + 0f)
				{
					num6 = (num4 = -(vector.y - num - 0f) / direction.y);
					vector += num6 * direction;
					if (num4 >= maxDist)
					{
						result = Vector3.zero;
						return false;
					}
				}
				int num7 = 0;
				for (;;)
				{
					float height = this.GetHeight(vector);
					num6 = num5 * Mathf.Abs(vector.y - height - 0f);
					vector += num6 * direction;
					num4 += num6;
					if (num7 >= 16 || num6 < 0.1f)
					{
						goto IL_1E2;
					}
					if (num4 >= maxDist)
					{
						break;
					}
					num7++;
				}
				return false;
				IL_1E2:
				if (num6 < 0.1f && num4 >= 0f)
				{
					result = vector;
					return true;
				}
				if (direction.y < 0f)
				{
					num6 = -(vector.y + num - 0f) / direction.y;
					Vector3 a = vector;
					Vector3 b = vector + num6 * ray.direction;
					for (int i = 0; i < 16; i++)
					{
						vector = (a + b) * 0.5f;
						float height2 = this.GetHeight(vector);
						if (vector.y - height2 - 0f > 0f)
						{
							a = vector;
						}
						else
						{
							b = vector;
						}
						if (math.abs(vector.y - height2) < 0.1f)
						{
							vector.y = height2;
							break;
						}
					}
					result = vector;
					return true;
				}
				return false;
			}
		}

		// Token: 0x06008EDD RID: 36573 RVA: 0x0032BE3C File Offset: 0x0032A03C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float MinLevel()
		{
			return -Mathf.Lerp(this.spectrumRanges[this.spectrum0], this.spectrumRanges[this.spectrum1], this.spectrumBlend);
		}

		// Token: 0x06008EDE RID: 36574 RVA: 0x0032BE64 File Offset: 0x0032A064
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float MaxLevel()
		{
			return Mathf.Lerp(this.spectrumRanges[this.spectrum0], this.spectrumRanges[this.spectrum1], this.spectrumBlend);
		}

		// Token: 0x06008EDF RID: 36575 RVA: 0x0032BE8C File Offset: 0x0032A08C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetHeight(Vector3[,,] simData, Vector3 position, float time, float beaufort, float distAttenFactor, float depthAttenFactor)
		{
			float x = global::TerrainMeta.Position.x;
			float z = global::TerrainMeta.Position.z;
			float x2 = global::TerrainMeta.OneOverSize.x;
			float z2 = global::TerrainMeta.OneOverSize.z;
			float x3 = (position.x - x) * x2;
			float y = (position.z - z) * z2;
			Vector2 uv = new Vector2(x3, y);
			float num = (global::TerrainTexturing.Instance != null) ? global::TerrainTexturing.Instance.GetCoarseDistanceToShore(position) : 0f;
			float f = (global::TerrainMeta.HeightMap != null) ? global::TerrainMeta.HeightMap.GetHeightFast(uv) : 0f;
			float num2 = Mathf.Clamp01(num / distAttenFactor);
			float num3 = Mathf.Clamp01(Mathf.Abs(f) / depthAttenFactor);
			Vector3 b = Vector3.zero;
			b = OceanSimulation.GetDisplacement(simData, position, time, beaufort);
			b = OceanSimulation.GetDisplacement(simData, position - b, time, beaufort);
			b = OceanSimulation.GetDisplacement(simData, position - b, time, beaufort);
			return OceanSimulation.GetDisplacement(simData, position - b, time, beaufort).y * num2 * num3;
		}

		// Token: 0x06008EE0 RID: 36576 RVA: 0x0032BF98 File Offset: 0x0032A198
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetDisplacement(Vector3[,,] simData, Vector3 position, float time, float beaufort)
		{
			int num;
			int num2;
			float num3;
			OceanSimulation.FindFrames(time, out num, out num2, out num3);
			int num4;
			int num5;
			float num6;
			OceanSimulation.FindSpectra(beaufort, out num4, out num5, out num6);
			return OceanSimulation.GetDisplacement(simData, position, num, num2, num3, num4, num5, num6);
		}

		// Token: 0x06008EE1 RID: 36577 RVA: 0x0032BFCC File Offset: 0x0032A1CC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetDisplacement(Vector3[,,] simData, Vector3 position, int frame0, int frame1, float frameBlend, int spectrum0, int spectrum1, float spectrumBlend)
		{
			float normX = position.x * OceanSimulation.oneOverOctave0Scale;
			float normZ = position.z * OceanSimulation.oneOverOctave0Scale;
			return OceanSimulation.GetDisplacement(simData, normX, normZ, frame0, frame1, frameBlend, spectrum0, spectrum1, spectrumBlend);
		}

		// Token: 0x06008EE2 RID: 36578 RVA: 0x0032C008 File Offset: 0x0032A208
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetDisplacement(Vector3[,,] simData, float normX, float normZ, int frame0, int frame1, float frameBlend, int spectrum0, int spectrum1, float spectrumBlend)
		{
			normX -= Mathf.Floor(normX);
			normZ -= Mathf.Floor(normZ);
			float num = normX * 256f - 0.5f;
			float num2 = normZ * 256f - 0.5f;
			int num3 = Mathf.FloorToInt(num);
			int num4 = Mathf.FloorToInt(num2);
			float t = num - (float)num3;
			float t2 = num2 - (float)num4;
			int x = num3;
			int y = num4;
			int x2 = num3 + 1;
			int y2 = num4 + 1;
			Vector3 displacement = OceanSimulation.GetDisplacement(simData, x, y, frame0, frame1, frameBlend, spectrum0, spectrum1, spectrumBlend);
			Vector3 displacement2 = OceanSimulation.GetDisplacement(simData, x2, y, frame0, frame1, frameBlend, spectrum0, spectrum1, spectrumBlend);
			Vector3 displacement3 = OceanSimulation.GetDisplacement(simData, x, y2, frame0, frame1, frameBlend, spectrum0, spectrum1, spectrumBlend);
			Vector3 displacement4 = OceanSimulation.GetDisplacement(simData, x2, y2, frame0, frame1, frameBlend, spectrum0, spectrum1, spectrumBlend);
			Vector3 a = Vector3.LerpUnclamped(displacement, displacement2, t);
			Vector3 b = Vector3.LerpUnclamped(displacement3, displacement4, t);
			return Vector3.LerpUnclamped(a, b, t2);
		}

		// Token: 0x06008EE3 RID: 36579 RVA: 0x0032C0E4 File Offset: 0x0032A2E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetDisplacement(Vector3[,,] simData, int x, int y, int frame0, int frame1, float frameBlend, int spectrum0, int spectrum1, float spectrumBlend)
		{
			int num = x * 256 + y;
			Vector3 a = Vector3.LerpUnclamped(simData[spectrum0, frame0, num], simData[spectrum1, frame0, num], spectrumBlend);
			Vector3 b = Vector3.LerpUnclamped(simData[spectrum0, frame1, num], simData[spectrum1, frame1, num], spectrumBlend);
			return Vector3.LerpUnclamped(a, b, frameBlend);
		}

		// Token: 0x06008EE4 RID: 36580 RVA: 0x0032C13C File Offset: 0x0032A33C
		public void Dispose()
		{
			if (this._batchPositionQueryArr.IsCreated)
			{
				this._batchPositionQueryArr.Dispose();
			}
			this.nativeSimData.Dispose();
		}

		// Token: 0x06008EE5 RID: 36581 RVA: 0x0032C164 File Offset: 0x0032A364
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void GetHeightBatch(Vector2[] positions, float[] heights, float[] shore, float[] terrainHeight)
		{
			Assert.IsTrue(positions.Length == heights.Length);
			this.PopulateBatchNative(positions);
			this._cachedBatchJob.OneOverOctave0Scale = OceanSimulation.oneOverOctave0Scale;
			this._cachedBatchJob.Frame0 = this.frame0;
			this._cachedBatchJob.Frame1 = this.frame1;
			this._cachedBatchJob.Spectrum0 = this.spectrum0;
			this._cachedBatchJob.Spectrum1 = this.spectrum1;
			this._cachedBatchJob.spectrumBlend = this.spectrumBlend;
			this._cachedBatchJob.frameBlend = this.frameBlend;
			this._cachedBatchJob.Positions = this._batchPositionQueryArr;
			this._cachedBatchJob.Count = positions.Length;
			ref this._cachedBatchJob.ScheduleByRef(positions.Length, global::GamePhysics.GetBatchSize(positions.Length, 4, 64), default(JobHandle)).Complete();
			for (int i = 0; i < heights.Length; i++)
			{
				heights[i] = this._batchPositionQueryArr[i].x * this.GetHeightAttenuation(shore[i], terrainHeight[i]);
			}
		}

		// Token: 0x06008EE6 RID: 36582 RVA: 0x0032C274 File Offset: 0x0032A474
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void GetHeightBatch(ReadOnlySpan<Vector2> positions, Span<float> heights, ReadOnlySpan<float> shore, ReadOnlySpan<float> terrainHeight)
		{
			Assert.IsTrue(positions.Length == heights.Length);
			this.PopulateBatchNative(positions);
			this._cachedBatchJob.OneOverOctave0Scale = OceanSimulation.oneOverOctave0Scale;
			this._cachedBatchJob.Frame0 = this.frame0;
			this._cachedBatchJob.Frame1 = this.frame1;
			this._cachedBatchJob.Spectrum0 = this.spectrum0;
			this._cachedBatchJob.Spectrum1 = this.spectrum1;
			this._cachedBatchJob.spectrumBlend = this.spectrumBlend;
			this._cachedBatchJob.frameBlend = this.frameBlend;
			this._cachedBatchJob.Positions = this._batchPositionQueryArr;
			this._cachedBatchJob.Count = positions.Length;
			ref this._cachedBatchJob.ScheduleByRef(positions.Length, global::GamePhysics.GetBatchSize(positions.Length, 4, 64), default(JobHandle)).Complete();
			for (int i = 0; i < heights.Length; i++)
			{
				*heights[i] = this._batchPositionQueryArr[i].x * this.GetHeightAttenuation(*shore[i], *terrainHeight[i]);
			}
		}

		// Token: 0x06008EE7 RID: 36583 RVA: 0x0032C3B0 File Offset: 0x0032A5B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void GetHeightBatch(NativeArray<float3> positions, Span<float> heights, ReadOnlySpan<float> shore, ReadOnlySpan<float> terrainHeight)
		{
			Assert.IsTrue(positions.Length == heights.Length);
			this._cachedBatchJob.OneOverOctave0Scale = OceanSimulation.oneOverOctave0Scale;
			this._cachedBatchJob.Frame0 = this.frame0;
			this._cachedBatchJob.Frame1 = this.frame1;
			this._cachedBatchJob.Spectrum0 = this.spectrum0;
			this._cachedBatchJob.Spectrum1 = this.spectrum1;
			this._cachedBatchJob.spectrumBlend = this.spectrumBlend;
			this._cachedBatchJob.frameBlend = this.frameBlend;
			this._cachedBatchJob.Positions = positions;
			this._cachedBatchJob.Count = positions.Length;
			ref this._cachedBatchJob.ScheduleByRef(positions.Length, global::GamePhysics.GetBatchSize(positions.Length, 4, 64), default(JobHandle)).Complete();
			for (int i = 0; i < heights.Length; i++)
			{
				*heights[i] = positions[i].x * this.GetHeightAttenuation(*shore[i], *terrainHeight[i]);
			}
		}

		// Token: 0x06008EE8 RID: 36584 RVA: 0x0032C4DC File Offset: 0x0032A6DC
		public void GetHeightsIndirect(NativeArray<Vector3>.ReadOnly pos, NativeArray<float>.ReadOnly shore, NativeArray<float>.ReadOnly terrainHeight, NativeArray<int>.ReadOnly indices, NativeArray<float> results)
		{
			this._heightsJobIndirect.Heights = results;
			this._heightsJobIndirect.Pos = pos;
			this._heightsJobIndirect.ShoreDists = shore;
			this._heightsJobIndirect.TerrainHeights = terrainHeight;
			this._heightsJobIndirect.Indices = indices;
			this._heightsJobIndirect.OneOverOctave0Scale = OceanSimulation.oneOverOctave0Scale;
			this._heightsJobIndirect.Frame0 = this.frame0;
			this._heightsJobIndirect.Frame1 = this.frame1;
			this._heightsJobIndirect.Spectrum0 = this.spectrum0;
			this._heightsJobIndirect.Spectrum1 = this.spectrum1;
			this._heightsJobIndirect.SpectrumBlend = this.spectrumBlend;
			this._heightsJobIndirect.FrameBlend = this.frameBlend;
			this._heightsJobIndirect.DistanceAttenuationFactor = this.distanceAttenuationFactor;
			this._heightsJobIndirect.DepthAttenuationFactor = this.depthAttenuationFactor;
			ref this._heightsJobIndirect.RunByRef<GetHeightsJobIndirect>();
		}

		// Token: 0x06008EE9 RID: 36585 RVA: 0x0032C5CC File Offset: 0x0032A7CC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float GetHeight(Vector3 position)
		{
			float heightAttenuation = this.GetHeightAttenuation(position);
			this._cachedBatchJob.OneOverOctave0Scale = OceanSimulation.oneOverOctave0Scale;
			this._cachedBatchJob.Frame0 = this.frame0;
			this._cachedBatchJob.Frame1 = this.frame1;
			this._cachedBatchJob.Spectrum0 = this.spectrum0;
			this._cachedBatchJob.Spectrum1 = this.spectrum1;
			this._cachedBatchJob.spectrumBlend = this.spectrumBlend;
			this._cachedBatchJob.frameBlend = this.frameBlend;
			this.PopulateBatchNative(position);
			this._cachedBatchJob.Positions = this._batchPositionQueryArr;
			this._cachedBatchJob.Count = 1;
			ref this._cachedBatchJob.RunByRef<GetHeightBatchedJob>();
			return this._cachedBatchJob.Positions[0].x * heightAttenuation;
		}

		// Token: 0x06008EEA RID: 36586 RVA: 0x0032C6A0 File Offset: 0x0032A8A0
		private void PopulateBatchNative(Vector3 position)
		{
			if (!this._batchPositionQueryArr.IsCreated || this._batchPositionQueryArr.Length < 1)
			{
				if (this._batchPositionQueryArr.IsCreated)
				{
					this._batchPositionQueryArr.Dispose();
				}
				this._batchPositionQueryArr = new NativeArray<float3>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			}
			this._batchPositionQueryArr[0] = position;
		}

		// Token: 0x06008EEB RID: 36587 RVA: 0x0032C700 File Offset: 0x0032A900
		private void PopulateBatchNative(Vector2[] positions)
		{
			if (!this._batchPositionQueryArr.IsCreated || this._batchPositionQueryArr.Length < positions.Length)
			{
				if (this._batchPositionQueryArr.IsCreated)
				{
					this._batchPositionQueryArr.Dispose();
				}
				this._batchPositionQueryArr = new NativeArray<float3>(positions.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			}
			for (int i = 0; i < positions.Length; i++)
			{
				this._batchPositionQueryArr[i] = positions[i].XZ3D();
			}
		}

		// Token: 0x06008EEC RID: 36588 RVA: 0x0032C780 File Offset: 0x0032A980
		private unsafe void PopulateBatchNative(ReadOnlySpan<Vector2> positions)
		{
			if (!this._batchPositionQueryArr.IsCreated || this._batchPositionQueryArr.Length < positions.Length)
			{
				if (this._batchPositionQueryArr.IsCreated)
				{
					this._batchPositionQueryArr.Dispose();
				}
				this._batchPositionQueryArr = new NativeArray<float3>(positions.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			}
			for (int i = 0; i < positions.Length; i++)
			{
				this._batchPositionQueryArr[i] = (*positions[i]).XZ3D();
			}
		}

		// Token: 0x06008EED RID: 36589 RVA: 0x0032C810 File Offset: 0x0032AA10
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float GetHeightAttenuation(float shore, float terrainHeight)
		{
			float num = Mathf.Clamp01(shore / this.distanceAttenuationFactor);
			float num2 = Mathf.Clamp01(Mathf.Abs(terrainHeight) / this.depthAttenuationFactor);
			return num * num2;
		}

		// Token: 0x06008EEE RID: 36590 RVA: 0x0032C840 File Offset: 0x0032AA40
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float GetHeightAttenuation(Vector3 position)
		{
			float x = global::TerrainMeta.Position.x;
			float z = global::TerrainMeta.Position.z;
			float x2 = global::TerrainMeta.OneOverSize.x;
			float z2 = global::TerrainMeta.OneOverSize.z;
			float x3 = (position.x - x) * x2;
			float y = (position.z - z) * z2;
			Vector2 uv = new Vector2(x3, y);
			float num = (global::TerrainTexturing.Instance != null) ? global::TerrainTexturing.Instance.GetCoarseDistanceToShore(position) : 0f;
			float f = (global::TerrainMeta.HeightMap != null) ? global::TerrainMeta.HeightMap.GetHeightFast(uv) : 0f;
			float num2 = Mathf.Clamp01(num / this.distanceAttenuationFactor);
			float num3 = Mathf.Clamp01(Mathf.Abs(f) / this.depthAttenuationFactor);
			return num2 * num3;
		}

		// Token: 0x04008871 RID: 34929
		public const int octaveCount = 3;

		// Token: 0x04008872 RID: 34930
		public const int simulationSize = 256;

		// Token: 0x04008873 RID: 34931
		public const int physicsSimulationSize = 256;

		// Token: 0x04008874 RID: 34932
		public const int physicsFrameRate = 4;

		// Token: 0x04008875 RID: 34933
		public const int physicsLooptime = 18;

		// Token: 0x04008876 RID: 34934
		public const int physicsFrameCount = 72;

		// Token: 0x04008877 RID: 34935
		public const float phsyicsDeltaTime = 0.25f;

		// Token: 0x04008878 RID: 34936
		public const float oneOverPhysicsSimulationSize = 0.00390625f;

		// Token: 0x04008879 RID: 34937
		public const int physicsFrameSize = 65536;

		// Token: 0x0400887A RID: 34938
		public const int physicsSpectrumOffset = 4718592;

		// Token: 0x0400887B RID: 34939
		private global::OceanSettings oceanSettings;

		// Token: 0x0400887C RID: 34940
		private float[] spectrumRanges;

		// Token: 0x0400887D RID: 34941
		private float distanceAttenuationFactor;

		// Token: 0x0400887E RID: 34942
		private float depthAttenuationFactor;

		// Token: 0x0400887F RID: 34943
		private static float oneOverOctave0Scale;

		// Token: 0x04008880 RID: 34944
		private static float[] beaufortValues;

		// Token: 0x04008881 RID: 34945
		private int spectrum0;

		// Token: 0x04008882 RID: 34946
		private int spectrum1;

		// Token: 0x04008883 RID: 34947
		private float spectrumBlend;

		// Token: 0x04008884 RID: 34948
		private int frame0;

		// Token: 0x04008885 RID: 34949
		private int frame1;

		// Token: 0x04008886 RID: 34950
		private float frameBlend;

		// Token: 0x04008887 RID: 34951
		private float currentTime;

		// Token: 0x04008888 RID: 34952
		private float prevUpdateComputeTime;

		// Token: 0x04008889 RID: 34953
		private float deltaTime;

		// Token: 0x0400888A RID: 34954
		private NativeOceanDisplacementShort3 nativeSimData;

		// Token: 0x0400888B RID: 34955
		private GetHeightBatchedJob _cachedBatchJob;

		// Token: 0x0400888C RID: 34956
		private GetHeightsJobIndirect _heightsJobIndirect;

		// Token: 0x0400888D RID: 34957
		private NativeArray<float3> _batchPositionQueryArr;
	}
}
