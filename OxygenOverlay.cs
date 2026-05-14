using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000627 RID: 1575
public class OxygenOverlay : MonoBehaviour
{
	// Token: 0x04002CFD RID: 11517
	[SerializeField]
	private UnityEngine.Rendering.PostProcessing.PostProcessVolume postProcessVolume;

	// Token: 0x04002CFE RID: 11518
	[SerializeField]
	private float smoothTime = 1f;

	// Token: 0x04002CFF RID: 11519
	[SerializeField]
	[Tooltip("If true, only show this effect when the player is mounted in a submarine.")]
	private bool submarinesOnly;
}
