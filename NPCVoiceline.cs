using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018FB RID: 6395
	[Serializable]
	public struct NPCVoiceline
	{
		// Token: 0x04008CAC RID: 36012
		public ENPCVoicelineCategory category;

		// Token: 0x04008CAD RID: 36013
		public string text;

		// Token: 0x04008CAE RID: 36014
		public AudioClip audioClip;

		// Token: 0x04008CAF RID: 36015
		public ENpcVoicelineImportance importance;

		// Token: 0x04008CB0 RID: 36016
		public bool otherNpcShouldSpeakFirst;

		// Token: 0x04008CB1 RID: 36017
		public bool allowOkResponse;

		// Token: 0x04008CB2 RID: 36018
		public int index;

		// Token: 0x04008CB3 RID: 36019
		public float duration;
	}
}
