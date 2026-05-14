using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x02001683 RID: 5763
	public class FBasic_Rotator : MonoBehaviour
	{
		// Token: 0x06008258 RID: 33368 RVA: 0x002DF054 File Offset: 0x002DD254
		protected virtual void Update()
		{
			float num;
			if (this.UnscaledDeltaTime)
			{
				num = Time.unscaledDeltaTime;
			}
			else
			{
				num = Time.deltaTime;
			}
			base.transform.localRotation *= Quaternion.AngleAxis(num * this.RotationSpeed, this.RotationAxis);
		}

		// Token: 0x04007BD5 RID: 31701
		public Vector3 RotationAxis = new Vector3(0f, 1f, 0f);

		// Token: 0x04007BD6 RID: 31702
		public float RotationSpeed = 100f;

		// Token: 0x04007BD7 RID: 31703
		public bool UnscaledDeltaTime;
	}
}
