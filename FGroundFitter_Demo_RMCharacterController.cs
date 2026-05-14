using System;
using FIMSpace.Basics;
using FIMSpace.GroundFitter;
using UnityEngine;

// Token: 0x02001346 RID: 4934
public class FGroundFitter_Demo_RMCharacterController : FIMSpace.GroundFitter.FSimpleFitter
{
	// Token: 0x060071A7 RID: 29095 RVA: 0x002827EC File Offset: 0x002809EC
	protected override void Start()
	{
		base.Start();
		this.animator = base.GetComponentInChildren<Animator>();
		this.clips = new FIMSpace.Basics.FAnimationClips(this.animator);
		this.clips.AddClip("Idle", false);
		this.clips.AddClip("Walk", false);
		this.clips.AddClip("RotateL", false);
		this.clips.AddClip("RotateR", false);
	}

	// Token: 0x060071A8 RID: 29096 RVA: 0x00282860 File Offset: 0x00280A60
	public void Update()
	{
		if (this.optionalCharContr)
		{
			if (this.optionalCharContr.isGrounded)
			{
				this.gravity = 0f;
			}
			else
			{
				this.gravity += Time.deltaTime * 10f;
				this.optionalCharContr.Move(Vector3.down * this.gravity * Time.deltaTime);
			}
		}
		if (Input.GetKey(KeyCode.A))
		{
			this.clips.CrossFade("RotateL", 0.25f, 0f, false);
			return;
		}
		if (Input.GetKey(KeyCode.D))
		{
			this.clips.CrossFade("RotateR", 0.25f, 0f, false);
			return;
		}
		if (Input.GetKey(KeyCode.W))
		{
			this.clips.CrossFade("Walk", 0.25f, 0f, false);
			return;
		}
		this.clips.CrossFade("Idle", 0.25f, 0f, false);
	}

	// Token: 0x04006AFA RID: 27386
	protected FIMSpace.Basics.FAnimationClips clips;

	// Token: 0x04006AFB RID: 27387
	protected Animator animator;

	// Token: 0x04006AFC RID: 27388
	private float gravity;
}
