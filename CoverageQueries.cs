using System;
using System.Collections.Generic;
using Development.Attributes;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200133D RID: 4925
[Development.Attributes.ResetStaticFields]
[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(Camera))]
public class CoverageQueries : MonoBehaviour
{
	// Token: 0x04006AD4 RID: 27348
	public float depthBias = -0.1f;

	// Token: 0x04006AD5 RID: 27349
	public bool debug;

	// Token: 0x0200133E RID: 4926
	public class BufferSet
	{
		// Token: 0x0600718D RID: 29069 RVA: 0x002821D0 File Offset: 0x002803D0
		public void Attach(Material coverageMat)
		{
			this.coverageMat = coverageMat;
		}

		// Token: 0x0600718E RID: 29070 RVA: 0x002821DC File Offset: 0x002803DC
		public void Dispose(bool data = true)
		{
			if (this.inputTexture != null)
			{
				UnityEngine.Object.DestroyImmediate(this.inputTexture);
				this.inputTexture = null;
			}
			if (this.resultTexture != null)
			{
				RenderTexture.active = null;
				this.resultTexture.Release();
				UnityEngine.Object.DestroyImmediate(this.resultTexture);
				this.resultTexture = null;
			}
			if (data)
			{
				this.inputData = new Color[0];
				this.resultData = new Color32[0];
			}
		}

		// Token: 0x0600718F RID: 29071 RVA: 0x00282258 File Offset: 0x00280458
		public bool CheckResize(int count)
		{
			if (count > this.inputData.Length || (this.resultTexture != null && !this.resultTexture.IsCreated()))
			{
				this.Dispose(false);
				this.width = Mathf.CeilToInt(Mathf.Sqrt((float)count));
				this.height = Mathf.CeilToInt((float)count / (float)this.width);
				this.inputTexture = new Texture2D(this.width, this.height, TextureFormat.RGBAFloat, false, true);
				this.inputTexture.name = "_Input";
				this.inputTexture.filterMode = FilterMode.Point;
				this.inputTexture.wrapMode = TextureWrapMode.Clamp;
				this.resultTexture = new RenderTexture(this.width, this.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
				this.resultTexture.name = "_Result";
				this.resultTexture.filterMode = FilterMode.Point;
				this.resultTexture.wrapMode = TextureWrapMode.Clamp;
				this.resultTexture.useMipMap = false;
				this.resultTexture.Create();
				int num = this.resultData.Length;
				int num2 = this.width * this.height;
				Array.Resize<Color>(ref this.inputData, num2);
				Array.Resize<Color32>(ref this.resultData, num2);
				Color32 color = new Color32(byte.MaxValue, 0, 0, 0);
				for (int i = num; i < num2; i++)
				{
					this.resultData[i] = color;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06007190 RID: 29072 RVA: 0x002823B4 File Offset: 0x002805B4
		public void UploadData()
		{
			if (this.inputData.Length != 0)
			{
				this.inputTexture.SetPixels(this.inputData);
				this.inputTexture.Apply();
			}
		}

		// Token: 0x06007191 RID: 29073 RVA: 0x002823DC File Offset: 0x002805DC
		public void Dispatch(int count)
		{
			if (this.inputData.Length != 0)
			{
				RenderBuffer activeColorBuffer = Graphics.activeColorBuffer;
				RenderBuffer activeDepthBuffer = Graphics.activeDepthBuffer;
				this.coverageMat.SetTexture("_Input", this.inputTexture);
				Graphics.Blit(this.inputTexture, this.resultTexture, this.coverageMat, 0);
				Graphics.SetRenderTarget(activeColorBuffer, activeDepthBuffer);
			}
		}

		// Token: 0x06007192 RID: 29074 RVA: 0x00282434 File Offset: 0x00280634
		public void IssueRead()
		{
			if (this.asyncRequests.Count < 10)
			{
				this.asyncRequests.Enqueue(AsyncGPUReadback.Request(this.resultTexture, 0, null));
			}
		}

		// Token: 0x06007193 RID: 29075 RVA: 0x00282460 File Offset: 0x00280660
		public void GetResults()
		{
			if (this.resultData.Length != 0)
			{
				while (this.asyncRequests.Count > 0)
				{
					AsyncGPUReadbackRequest asyncGPUReadbackRequest = this.asyncRequests.Peek();
					if (asyncGPUReadbackRequest.hasError)
					{
						this.asyncRequests.Dequeue();
					}
					else
					{
						if (!asyncGPUReadbackRequest.done)
						{
							break;
						}
						NativeArray<Color32> data = asyncGPUReadbackRequest.GetData<Color32>(0);
						for (int i = 0; i < data.Length; i++)
						{
							this.resultData[i] = data[i];
						}
						this.asyncRequests.Dequeue();
					}
				}
			}
		}

		// Token: 0x04006AD6 RID: 27350
		public int width;

		// Token: 0x04006AD7 RID: 27351
		public int height;

		// Token: 0x04006AD8 RID: 27352
		public Texture2D inputTexture;

		// Token: 0x04006AD9 RID: 27353
		public RenderTexture resultTexture;

		// Token: 0x04006ADA RID: 27354
		public Color[] inputData = new Color[0];

		// Token: 0x04006ADB RID: 27355
		public Color32[] resultData = new Color32[0];

		// Token: 0x04006ADC RID: 27356
		private Material coverageMat;

		// Token: 0x04006ADD RID: 27357
		private const int MaxAsyncGPUReadbackRequests = 10;

		// Token: 0x04006ADE RID: 27358
		private Queue<AsyncGPUReadbackRequest> asyncRequests = new Queue<AsyncGPUReadbackRequest>();
	}

	// Token: 0x0200133F RID: 4927
	public enum RadiusSpace
	{
		// Token: 0x04006AE0 RID: 27360
		ScreenNormalized,
		// Token: 0x04006AE1 RID: 27361
		World
	}

	// Token: 0x02001340 RID: 4928
	public class Query
	{
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06007195 RID: 29077 RVA: 0x0028251C File Offset: 0x0028071C
		public bool IsRegistered
		{
			get
			{
				return this.intern.id >= 0;
			}
		}

		// Token: 0x04006AE2 RID: 27362
		public global::CoverageQueries.Query.Input input;

		// Token: 0x04006AE3 RID: 27363
		public global::CoverageQueries.Query.Internal intern;

		// Token: 0x04006AE4 RID: 27364
		public global::CoverageQueries.Query.Result result;

		// Token: 0x02001341 RID: 4929
		public struct Input
		{
			// Token: 0x04006AE5 RID: 27365
			public Vector3 position;

			// Token: 0x04006AE6 RID: 27366
			public global::CoverageQueries.RadiusSpace radiusSpace;

			// Token: 0x04006AE7 RID: 27367
			public float radius;

			// Token: 0x04006AE8 RID: 27368
			public int sampleCount;

			// Token: 0x04006AE9 RID: 27369
			public float smoothingSpeed;
		}

		// Token: 0x02001342 RID: 4930
		public struct Internal
		{
			// Token: 0x06007197 RID: 29079 RVA: 0x00282538 File Offset: 0x00280738
			public void Reset()
			{
				this.id = -1;
			}

			// Token: 0x04006AEA RID: 27370
			public int id;
		}

		// Token: 0x02001343 RID: 4931
		public struct Result
		{
			// Token: 0x06007198 RID: 29080 RVA: 0x00282544 File Offset: 0x00280744
			public void Reset()
			{
				this.passed = 0;
				this.coverage = 0f;
				this.smoothCoverage = 0f;
				this.weightedCoverage = 0f;
				this.weightedSmoothCoverage = 0f;
				this.originOccluded = true;
				this.frame = -1;
				this.originVisibility = 0f;
				this.originSmoothVisibility = 0f;
			}

			// Token: 0x04006AEB RID: 27371
			public int passed;

			// Token: 0x04006AEC RID: 27372
			public float coverage;

			// Token: 0x04006AED RID: 27373
			public float smoothCoverage;

			// Token: 0x04006AEE RID: 27374
			public float weightedCoverage;

			// Token: 0x04006AEF RID: 27375
			public float weightedSmoothCoverage;

			// Token: 0x04006AF0 RID: 27376
			public bool originOccluded;

			// Token: 0x04006AF1 RID: 27377
			public int frame;

			// Token: 0x04006AF2 RID: 27378
			public float originVisibility;

			// Token: 0x04006AF3 RID: 27379
			public float originSmoothVisibility;
		}
	}
}
