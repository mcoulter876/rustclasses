using System;
using FIMSpace.FLook;
using FIMSpace.FSpine;
using FIMSpace.FTail;
using Network;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200184A RID: 6218
	public class NPCAnimController : global::EntityComponent<global::BaseEntity>, IClientComponent
	{
		// Token: 0x06008FFD RID: 36861 RVA: 0x00330EF0 File Offset: 0x0032F0F0
		public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
		{
			using (TimeWarning.New("NPCAnimController.OnRpcMessage", 0))
			{
			}
			return base.OnRpcMessage(player, rpc, msg);
		}

		// Token: 0x040089F4 RID: 35316
		[SerializeField]
		private string animationsPrefix = "wolf_";

		// Token: 0x040089F5 RID: 35317
		[SerializeField]
		private string[] animationBlacklist = new string[]
		{
			"prowl",
			"walk",
			"trot",
			"run"
		};

		// Token: 0x040089F6 RID: 35318
		[ClientVar(ClientAdmin = true)]
		public static float lookInterpSpeed = 3f;

		// Token: 0x040089F7 RID: 35319
		[ClientVar(ClientAdmin = true)]
		public static float spineInterpSpeed = 3f;

		// Token: 0x040089F8 RID: 35320
		[SerializeField]
		private NPCAnimController.AnimatorType animatorType;

		// Token: 0x040089F9 RID: 35321
		[SerializeField]
		private Animator animator;

		// Token: 0x040089FA RID: 35322
		[SerializeField]
		private FIMSpace.FSpine.FSpineAnimator spineAnimator;

		// Token: 0x040089FB RID: 35323
		[SerializeField]
		private FIMSpace.FLook.FLookAnimator lookAnimator;

		// Token: 0x040089FC RID: 35324
		[SerializeField]
		private FIMSpace.FTail.TailAnimator2 tailAnimator;

		// Token: 0x040089FD RID: 35325
		[SerializeField]
		private float maxPitchToConformToSlope = 30f;

		// Token: 0x040089FE RID: 35326
		[SerializeField]
		private bool onlyConformPitchToSlope = true;

		// Token: 0x040089FF RID: 35327
		[SerializeField]
		private float posInterpSpeed = 10f;

		// Token: 0x04008A00 RID: 35328
		[SerializeField]
		private float rotInterpSpeed = 2f;

		// Token: 0x04008A01 RID: 35329
		[SerializeField]
		private float snapVerticalOffset;

		// Token: 0x04008A02 RID: 35330
		[SerializeField]
		public bool enableLookAtDuringLocomotion = true;

		// Token: 0x04008A03 RID: 35331
		[SerializeField]
		public bool enableLookAtDuringProwl = true;

		// Token: 0x04008A04 RID: 35332
		[SerializeField]
		private AnimationClip[] animationsWithLookAt;

		// Token: 0x04008A05 RID: 35333
		[SerializeField]
		private AnimationClip[] animationsWithSpineDeform;

		// Token: 0x0200184B RID: 6219
		public enum AnimatorType
		{
			// Token: 0x04008A07 RID: 35335
			NoStrafe,
			// Token: 0x04008A08 RID: 35336
			Strafe
		}
	}
}
