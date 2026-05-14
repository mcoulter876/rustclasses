using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;

namespace Instancing
{
	// Token: 0x0200144E RID: 5198
	public class GPUBuffer<[IsUnmanaged] T> : GPUBuffer, IDisposable where T : struct, ValueType
	{
		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06007620 RID: 30240 RVA: 0x00299814 File Offset: 0x00297A14
		// (set) Token: 0x06007621 RID: 30241 RVA: 0x0029981C File Offset: 0x00297A1C
		public int BufferVersion { get; private set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06007622 RID: 30242 RVA: 0x00299828 File Offset: 0x00297A28
		// (set) Token: 0x06007623 RID: 30243 RVA: 0x00299830 File Offset: 0x00297A30
		public GraphicsBuffer Buffer { get; private set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06007624 RID: 30244 RVA: 0x0029983C File Offset: 0x00297A3C
		// (set) Token: 0x06007625 RID: 30245 RVA: 0x00299844 File Offset: 0x00297A44
		public GPUBuffer.Target Type { get; private set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06007626 RID: 30246 RVA: 0x00299850 File Offset: 0x00297A50
		// (set) Token: 0x06007627 RID: 30247 RVA: 0x00299858 File Offset: 0x00297A58
		public int count { get; private set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06007628 RID: 30248 RVA: 0x00299864 File Offset: 0x00297A64
		// (set) Token: 0x06007629 RID: 30249 RVA: 0x0029986C File Offset: 0x00297A6C
		public int stride { get; private set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x0600762A RID: 30250 RVA: 0x00299878 File Offset: 0x00297A78
		public int ByteLength
		{
			get
			{
				return this.count * this.stride;
			}
		}

		// Token: 0x0600762B RID: 30251 RVA: 0x00299888 File Offset: 0x00297A88
		public GPUBuffer(int length, GPUBuffer.Target target)
		{
			this.count = length;
			this.stride = Marshal.SizeOf<T>();
			this.Type = target;
			switch (target)
			{
			case GPUBuffer.Target.Structured:
				this._type = GraphicsBuffer.Target.Structured;
				break;
			case GPUBuffer.Target.IndirectArgs:
				this._type = GraphicsBuffer.Target.IndirectArguments;
				break;
			case GPUBuffer.Target.Vertex:
				this._type = GraphicsBuffer.Target.Vertex;
				break;
			case GPUBuffer.Target.Index:
				this._type = GraphicsBuffer.Target.Index;
				break;
			case GPUBuffer.Target.Raw:
				this._type = GraphicsBuffer.Target.Raw;
				break;
			default:
				throw new NotImplementedException(string.Format("GPUBuffer Target '{0}'", target));
			}
			this.Buffer = new GraphicsBuffer(this._type, length, this.stride);
			this.ClearData();
		}

		// Token: 0x0600762C RID: 30252 RVA: 0x00299938 File Offset: 0x00297B38
		public void SetData(List<T> data)
		{
			this.Buffer.SetData<T>(data);
		}

		// Token: 0x0600762D RID: 30253 RVA: 0x00299948 File Offset: 0x00297B48
		public void SetData(List<int> data, int nativeArrayIndex, int computeBufferIndex, int length)
		{
			this.Buffer.SetData<int>(data, nativeArrayIndex, computeBufferIndex, length);
		}

		// Token: 0x0600762E RID: 30254 RVA: 0x0029995C File Offset: 0x00297B5C
		public void SetData(T[] data)
		{
			this.Buffer.SetData(data);
		}

		// Token: 0x0600762F RID: 30255 RVA: 0x0029996C File Offset: 0x00297B6C
		public void SetData(T[] data, int nativeArrayIndex, int computeBufferIndex, int length)
		{
			this.Buffer.SetData(data, nativeArrayIndex, computeBufferIndex, length);
		}

		// Token: 0x06007630 RID: 30256 RVA: 0x00299980 File Offset: 0x00297B80
		public void SetData(NativeArray<T> data)
		{
			this.Buffer.SetData<T>(data);
		}

		// Token: 0x06007631 RID: 30257 RVA: 0x00299990 File Offset: 0x00297B90
		public void SetData(NativeArray<T> data, int nativeArrayIndex, int computeBufferIndex, int length)
		{
			this.Buffer.SetData<T>(data, nativeArrayIndex, computeBufferIndex, length);
		}

		// Token: 0x06007632 RID: 30258 RVA: 0x002999A4 File Offset: 0x00297BA4
		public void ClearData()
		{
			using (NativeArray<T> data = new NativeArray<T>(this.count, Allocator.Temp, NativeArrayOptions.ClearMemory))
			{
				this.Buffer.SetData<T>(data);
			}
		}

		// Token: 0x06007633 RID: 30259 RVA: 0x002999EC File Offset: 0x00297BEC
		public void Expand(int newCapacity, bool preserveData = false)
		{
			GraphicsBuffer graphicsBuffer = new GraphicsBuffer(this._type, newCapacity, this.stride);
			int bufferVersion = this.BufferVersion;
			this.BufferVersion = bufferVersion + 1;
			if (preserveData)
			{
				T[] data = new T[newCapacity];
				this.Buffer.GetData(data, 0, 0, this.count);
				graphicsBuffer.SetData(data);
			}
			this.Dispose();
			this.Buffer = graphicsBuffer;
			this.count = newCapacity;
			if (!preserveData)
			{
				this.ClearData();
			}
		}

		// Token: 0x06007634 RID: 30260 RVA: 0x00299A60 File Offset: 0x00297C60
		public void EnsureCapacity(int size, bool preserveData = false, float expandRatio = 2f)
		{
			if (this.Buffer.count < size)
			{
				int newCapacity = (int)((float)size * expandRatio);
				this.Expand(newCapacity, preserveData);
			}
		}

		// Token: 0x06007635 RID: 30261 RVA: 0x00299A8C File Offset: 0x00297C8C
		public void Dispose()
		{
			GraphicsBuffer buffer = this.Buffer;
			if (buffer != null)
			{
				buffer.Dispose();
			}
			this.Buffer = null;
		}

		// Token: 0x04006FB9 RID: 28601
		private GraphicsBuffer.Target _type;
	}
}
