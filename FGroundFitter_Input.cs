using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E8 RID: 5864
	public class FGroundFitter_Input : FGroundFitter_InputBase
	{
		// Token: 0x0600868F RID: 34447 RVA: 0x002F83E4 File Offset: 0x002F65E4
		protected virtual void Update()
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				this.TriggerJump();
			}
			Vector3 zero = Vector3.zero;
			if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
			{
				if (Input.GetKey(KeyCode.LeftShift))
				{
					base.Sprint = true;
				}
				else
				{
					base.Sprint = false;
				}
				if (Input.GetKey(KeyCode.W))
				{
					zero.z += 1f;
				}
				if (Input.GetKey(KeyCode.A))
				{
					zero.x -= 1f;
				}
				if (Input.GetKey(KeyCode.D))
				{
					zero.x += 1f;
				}
				if (Input.GetKey(KeyCode.S))
				{
					zero.z -= 1f;
				}
				zero.Normalize();
				base.RotationOffset = Quaternion.LookRotation(zero).eulerAngles.y;
				base.MoveVector = Vector3.forward;
			}
			else
			{
				base.Sprint = false;
				base.MoveVector = Vector3.zero;
			}
			if (Input.GetKey(KeyCode.X))
			{
				base.MoveVector -= Vector3.forward;
			}
			if (Input.GetKey(KeyCode.Q))
			{
				base.MoveVector += Vector3.left;
			}
			if (Input.GetKey(KeyCode.E))
			{
				base.MoveVector += Vector3.right;
			}
			base.MoveVector.Normalize();
			this.controller.Sprint = base.Sprint;
			this.controller.MoveVector = base.MoveVector;
			this.controller.RotationOffset = base.RotationOffset;
		}
	}
}
