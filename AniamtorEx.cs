using System;
using UnityEngine.Animations;

namespace UnityEngine
{
	// Token: 0x020014E0 RID: 5344
	public static class AniamtorEx
	{
		// Token: 0x060077ED RID: 30701 RVA: 0x002A3868 File Offset: 0x002A1A68
		public static void SetFloatFixed(this Animator animator, int id, float value, float dampTime, float deltaTime)
		{
			if (value == 0f)
			{
				float @float = animator.GetFloat(id);
				if (@float == 0f)
				{
					return;
				}
				if (@float < 1E-45f)
				{
					animator.SetFloat(id, 0f);
					return;
				}
			}
			animator.SetFloat(id, value, dampTime, deltaTime);
		}

		// Token: 0x060077EE RID: 30702 RVA: 0x002A38B0 File Offset: 0x002A1AB0
		public static void SetFloatFixed(this AnimatorControllerPlayable playable, int id, float value, float dampTime, float deltaTime)
		{
			float @float = playable.GetFloat(id);
			if (value == 0f)
			{
				if (@float == 0f)
				{
					return;
				}
				if (@float < 1E-45f)
				{
					playable.SetFloat(id, 0f);
					return;
				}
			}
			float value2 = Mathf.Lerp(@float, value, deltaTime / Mathf.Max(dampTime, 0.0001f));
			playable.SetFloat(id, value2);
		}

		// Token: 0x060077EF RID: 30703 RVA: 0x002A390C File Offset: 0x002A1B0C
		public static void SetBoolChecked(this AnimatorControllerPlayable playable, int id, bool value)
		{
			if (playable.GetBool(id) != value)
			{
				playable.SetBool(id, value);
			}
		}

		// Token: 0x060077F0 RID: 30704 RVA: 0x002A3924 File Offset: 0x002A1B24
		public static void SetBoolChecked(this Animator animator, int id, bool value)
		{
			if (animator.GetBool(id) != value)
			{
				animator.SetBool(id, value);
			}
		}
	}
}
