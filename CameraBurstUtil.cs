using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CompanionServer.Cameras
{
	// Token: 0x02001427 RID: 5159
	internal static class CameraBurstUtil
	{
		// Token: 0x060075D5 RID: 30165 RVA: 0x00298130 File Offset: 0x00296330
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetColliderId(this RaycastHit hit)
		{
			return hit.colliderInstanceID;
		}

		// Token: 0x060075D6 RID: 30166 RVA: 0x0029813C File Offset: 0x0029633C
		public unsafe static Collider GetCollider(int colliderInstanceId)
		{
			CameraBurstUtil.RaycastHitPublic raycastHitPublic = new CameraBurstUtil.RaycastHitPublic
			{
				m_Collider = colliderInstanceId
			};
			return ((RaycastHit*)(&raycastHitPublic))->collider;
		}

		// Token: 0x02001428 RID: 5160
		private struct RaycastHitPublic
		{
			// Token: 0x04006F22 RID: 28450
			public Vector3 m_Point;

			// Token: 0x04006F23 RID: 28451
			public Vector3 m_Normal;

			// Token: 0x04006F24 RID: 28452
			public uint m_FaceID;

			// Token: 0x04006F25 RID: 28453
			public float m_Distance;

			// Token: 0x04006F26 RID: 28454
			public Vector2 m_UV;

			// Token: 0x04006F27 RID: 28455
			public int m_Collider;
		}
	}
}
