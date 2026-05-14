using System;
using System.IO;
using Rust.Water5;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000EB7 RID: 3767
[CreateAssetMenu(fileName = "New Ocean Settings", menuName = "Water5/Ocean Settings")]
public class OceanSettings : ScriptableObject
{
	// Token: 0x060064FD RID: 25853 RVA: 0x002476E8 File Offset: 0x002458E8
	public unsafe Rust.Water5.OceanDisplacementShort3[,,] LoadSimData()
	{
		Rust.Water5.OceanDisplacementShort3[,,] array = new Rust.Water5.OceanDisplacementShort3[this.spectrumSettings.Length, 72, 65536];
		string path = Application.streamingAssetsPath + "/" + base.name + ".physicsdata.dat";
		if (!File.Exists(path))
		{
			Debug.Log("Simulation Data not found");
			return array;
		}
		byte[] array2 = File.ReadAllBytes(path);
		byte[] array3;
		byte* source;
		if ((array3 = array2) == null || array3.Length == 0)
		{
			source = null;
		}
		else
		{
			source = &array3[0];
		}
		Rust.Water5.OceanDisplacementShort3[,,] array4;
		Rust.Water5.OceanDisplacementShort3* destination;
		if ((array4 = array) == null || array4.Length == 0)
		{
			destination = null;
		}
		else
		{
			destination = &array4[0, 0, 0];
		}
		UnsafeUtility.MemCpy((void*)destination, (void*)source, (long)array2.Length);
		array4 = null;
		array3 = null;
		return array;
	}

	// Token: 0x060064FE RID: 25854 RVA: 0x00247790 File Offset: 0x00245990
	internal unsafe NativeOceanDisplacementShort3 LoadNativeSimData()
	{
		NativeOceanDisplacementShort3 result = NativeOceanDisplacementShort3.Create(this.spectrumSettings.Length, 72, 65536);
		string path = Application.streamingAssetsPath + "/" + base.name + ".physicsdata.dat";
		if (!File.Exists(path))
		{
			Debug.Log("Simulation Data not found");
			return result;
		}
		byte[] array = File.ReadAllBytes(path);
		void* unsafePtr = (void*)result.GetUnsafePtr();
		byte[] array2;
		byte* source;
		if ((array2 = array) == null || array2.Length == 0)
		{
			source = null;
		}
		else
		{
			source = &array2[0];
		}
		UnsafeUtility.MemCpy(unsafePtr, (void*)source, (long)array.Length);
		array2 = null;
		return result;
	}

	// Token: 0x04005441 RID: 21569
	[Header("Compute Shaders")]
	public ComputeShader waveSpectrumCompute;

	// Token: 0x04005442 RID: 21570
	public ComputeShader fftCompute;

	// Token: 0x04005443 RID: 21571
	public ComputeShader waveMergeCompute;

	// Token: 0x04005444 RID: 21572
	public ComputeShader waveInitialSpectrum;

	// Token: 0x04005445 RID: 21573
	[Header("Global Ocean Params")]
	public float[] octaveScales;

	// Token: 0x04005446 RID: 21574
	public float lamda;

	// Token: 0x04005447 RID: 21575
	public float windDirection;

	// Token: 0x04005448 RID: 21576
	public float distanceAttenuationFactor;

	// Token: 0x04005449 RID: 21577
	public float depthAttenuationFactor;

	// Token: 0x0400544A RID: 21578
	[Header("Ocean Spectra")]
	public Rust.Water5.OceanSpectrumSettings[] spectrumSettings;

	// Token: 0x0400544B RID: 21579
	[HideInInspector]
	public float[] spectrumRanges;
}
