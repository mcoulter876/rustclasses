using System;
using UnityEngine;

// Token: 0x02000EF8 RID: 3832
[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class Impostor : MonoBehaviour, IClientComponent, IPrefabPreProcess
{
	// Token: 0x060065CB RID: 26059 RVA: 0x0024A550 File Offset: 0x00248750
	private void OnEnable()
	{
	}

	// Token: 0x170007E2 RID: 2018
	// (get) Token: 0x060065CC RID: 26060 RVA: 0x0024A554 File Offset: 0x00248754
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060065CD RID: 26061 RVA: 0x0024A558 File Offset: 0x00248758
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x04005525 RID: 21797
	public global::ImpostorAsset asset;

	// Token: 0x04005526 RID: 21798
	[Header("Baking")]
	public GameObject reference;

	// Token: 0x04005527 RID: 21799
	public float angle;

	// Token: 0x04005528 RID: 21800
	public int resolution = 1024;

	// Token: 0x04005529 RID: 21801
	public int padding = 32;

	// Token: 0x0400552A RID: 21802
	public bool spriteOutlineAsMesh;
}
