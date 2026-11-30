using BlobGame.Audio;

namespace BlobGame.Player.StateMachine.States
{
    public sealed class BlobJumpState : BlobState
    {
        private bool jumpCutApplied;
        private bool jumpCutRequested;

        public BlobJumpState(BlobController blob) : base(blob)
        {
        }

        public override void Enter()
        {
            Blob.RestoreDashAvailability();
            jumpCutApplied = false;
            jumpCutRequested = false;
            Blob.SetGravity(Blob.RiseGravityScale);
            Blob.SetVerticalVelocity(Blob.GetCurrentJumpSpeed());

            // Read the active profile at takeoff; no audio state is cached on the player.
            BlobMovementConfig profile = Blob.CurrentMovementConfig;
            if (profile != null)
                AudioManager.PlaySound(profile.JumpClip, profile.JumpVolume);
        }

        public override BlobState Tick(float deltaTime)
        {
            if (Blob.Input.SprintPressed && Blob.TryUseDash())
                return Blob.SprintState;

            if (!jumpCutApplied && Blob.Input.JumpReleased && Blob.Body.linearVelocity.y > 0f)
                jumpCutRequested = true;

            return Blob.Body.linearVelocity.y <= 0f ? Blob.FallState : null;
        }

        public override void FixedTick(float fixedDeltaTime)
        {
            if (jumpCutRequested)
            {
                if (!jumpCutApplied && Blob.Body.linearVelocity.y > 0f)
                {
                    Blob.CutJump();
                    Blob.SetGravity(Blob.ReleasedRiseGravityScale);
                    jumpCutApplied = true;
                }

                // Consume the request even if ascent ended before this physics step.
                jumpCutRequested = false;
            }

            if (!Blob.IsGrappling && !Blob.PreserveGrappleMomentum)
                Blob.ApplyAirMovement();
        }
    }
}
