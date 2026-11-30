using UnityEngine;
using UnityEngine.Serialization;

namespace BlobGame.Player
{
    /// <summary>
    /// Shared, designer-authored locomotion tuning. Keep this asset immutable at
    /// runtime; per-player upgrades belong on BlobController's runtime state.
    /// </summary>
    [CreateAssetMenu(menuName = "Blob/Player/New Ability Movement Config", fileName = "BlobMovementConfig")]
    public sealed class BlobMovementConfig : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [SerializeField, Range(0f, 1f)] private float airControl = 0.8f;
        [SerializeField, Min(0f)] private float inputDeadZone = 0.05f;

        [Header("Sprint")]
        [SerializeField, Min(0f)] private float sprintBurstSpeed = 10f;
        [SerializeField, Min(0f)] private float sprintBurstDuration = 0.18f;
        [SerializeField, Min(0f)] private float sustainedSprintSpeed = 8f;

        [Header("Jump")]
        [SerializeField, Min(0f)] private float currentWeight = 3f;
        [SerializeField] private AnimationCurve jumpSpeedByWeight = new(
            new Keyframe(1f, 15f), new Keyframe(2f, 14f), new Keyframe(3f, 12.5f),
            new Keyframe(4f, 11f), new Keyframe(5f, 9.5f));
        [SerializeField, Min(0f)] private float riseGravityScale = 3f;
        [SerializeField, Min(0f)] private float releasedRiseGravityScale = 5f;
        [SerializeField, Min(0f)] private float fallGravityScale = 7f;
        [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.6f;
        [SerializeField, Min(0f)] private float maxFallSpeed = 20f;

        [Header("Ability")]
        [FormerlySerializedAs("abilityConfig")]
        [SerializeField] private global::NewAbilityConfig abilityDefinition;

        [Header("Presentation")]
        [Tooltip("Material name displayed in the HUD.")]
        [SerializeField] private string displayName;
        [Tooltip("HUD background color for this material. Choose a shade that keeps the label readable.")]
        [InspectorName("HUD Background Color")]
        [SerializeField] private Color hudBackgroundColor = new(0.14117648f, 0.24705882f, 0.17254902f, 1f);
        [Tooltip("Animation set used by this material/movement profile.")]
        [SerializeField] private BlobAnimationProfile animationProfile;

        [Header("Audio")]
        [Tooltip("Sound played when this material starts a jump.")]
        [SerializeField] private AudioClip jumpClip;
        [SerializeField, Range(0f, 1f)] private float jumpVolume = 1f;
        [Tooltip("Sound played when this material lands after being airborne.")]
        [SerializeField] private AudioClip landClip;
        [SerializeField, Range(0f, 1f)] private float landVolume = 1f;

        public float MoveSpeed => moveSpeed;
        public float AirControl => airControl;
        public float InputDeadZone => inputDeadZone;
        public float SprintBurstSpeed => sprintBurstSpeed;
        public float SprintBurstDuration => sprintBurstDuration;
        public float SustainedSprintSpeed => sustainedSprintSpeed;
        public float CurrentWeight => currentWeight;
        public float RiseGravityScale => riseGravityScale;
        public float ReleasedRiseGravityScale => releasedRiseGravityScale;
        public float FallGravityScale => fallGravityScale;
        public float JumpCutMultiplier => jumpCutMultiplier;
        public float MaxFallSpeed => maxFallSpeed;
        public global::NewAbilityConfig AbilityDefinition => abilityDefinition;
        public GrappleConfig GrappleAbilityConfig => abilityDefinition != null
            ? abilityDefinition.AbilityConfig as GrappleConfig
            : null;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public Color HudBackgroundColor => hudBackgroundColor;
        public BlobAnimationProfile AnimationProfile => animationProfile;
        public AudioClip JumpClip => jumpClip;
        public float JumpVolume => jumpVolume;
        public AudioClip LandClip => landClip;
        public float LandVolume => landVolume;
        

        public float EvaluateJumpSpeed(float weight) => jumpSpeedByWeight.Evaluate(weight);
    }
}
