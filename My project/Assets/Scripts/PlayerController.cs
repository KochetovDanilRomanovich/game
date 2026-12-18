using LucasoftArts.InfiniteCharacterForge;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private PixelCharacterAnimator characterAnimator;
    private PixelCharacterView characterView;
    private Vector2 moveInput;
    private bool isRunning;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        characterAnimator = GetComponent<PixelCharacterAnimator>();
        characterView = GetComponent<PixelCharacterView>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(horizontal, vertical).normalized;

        UpdateAnimation(horizontal, vertical);
    }

    void UpdateAnimation(float horizontal, float vertical)
    {
        bool isMoving = Mathf.Abs(horizontal) > 0f || Mathf.Abs(vertical) > 0f;
        if (isMoving != isRunning)
        {
            isRunning = isMoving;
            if (characterAnimator != null)
                characterAnimator.Play(isRunning ? ForgeAnimation.Run : ForgeAnimation.Idle);
        }

        if (characterView == null) return;

        Facing facing = characterView.definition.facing;
        ViewAngle view = ViewAngle.ThreeQuarterFront;

        if (isMoving)
        {
            if (horizontal > 0f)
            {
                facing = Facing.Right;
                view = vertical > 0f ? ViewAngle.ThreeQuarterBack : ViewAngle.ThreeQuarterFront;
            }
            else if (horizontal < 0f)
            {
                facing = Facing.Left;
                view = vertical > 0f ? ViewAngle.ThreeQuarterBack : ViewAngle.ThreeQuarterFront;
            }
            else
            {
                view = vertical > 0f ? ViewAngle.Back : ViewAngle.Front;
            }
        }

        SetPose(facing, view);
    }

    void SetPose(Facing facing, ViewAngle view)
    {
        CharacterDefinition definition = characterView.definition;
        if (definition.facing == facing && definition.view == view) return;

        CharacterDefinition posedDefinition = definition.Clone();
        posedDefinition.facing = facing;
        posedDefinition.view = view;
        characterView.SetDefinition(posedDefinition);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    public void IncreaseSpeed(float amount)
    {
        moveSpeed += amount;
    }
}
