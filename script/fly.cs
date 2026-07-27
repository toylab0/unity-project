using UnityEngine;

public class fly : MonoBehaviour
{
    [Header("Avatar Bones")]
    public Animator avatarAnimator;

    [Header("Camera Flight Settings")]
    public float flySpeed = 3f;           // 飛行速度
    public float swingThreshold = 0.08f;  // 擺動幅度門檻（單位：m）
    public float swingFrequency = 1.5f;   // 每秒需要幾次擺動才觸發
    public float flightDuration = 2f;     // 每次觸發持續飛行秒數

    // X軸20度方向 = 斜上方飛行向量
    private Vector3 flyDirection;

    private float leftWristPrevY;
    private float rightWristPrevY;

    private int swingCount = 0;
    private float swingTimer = 0f;
    private float flightTimer = 0f;
    private bool isFlying = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 往斜上方（X軸轉20度）的方向
        flyDirection = Quaternion.AngleAxis(-20f, Vector3.right) * Vector3.forward;

        // 取得初始手腕位置
        var leftWrist = avatarAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
        var rightWrist = avatarAnimator.GetBoneTransform(HumanBodyBones.RightHand);
        if (leftWrist) leftWristPrevY = leftWrist.position.y;
        if (rightWrist) rightWristPrevY = rightWrist.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        DetectWristSwing();

        // 飛行計時
        if (isFlying)
        {
            transform.position += flyDirection * flySpeed * Time.deltaTime;
            flightTimer -= Time.deltaTime;
            if (flightTimer <= 0f) isFlying = false;
        }

        // 擺動計時視窗（滑動時間窗口）
        swingTimer += Time.deltaTime;
        if (swingTimer > 1f / swingFrequency)
        {
            swingCount = 0;
            swingTimer = 0f;
        }
    }
    void DetectWristSwing()
    {
        var leftWrist = avatarAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
        var rightWrist = avatarAnimator.GetBoneTransform(HumanBodyBones.RightHand);

        if (leftWrist == null || rightWrist == null) return;

        float leftDelta = Mathf.Abs(leftWrist.position.y - leftWristPrevY);
        float rightDelta = Mathf.Abs(rightWrist.position.y - rightWristPrevY);

        // 雙手同時擺動才算（像揮翅膀）
        if (leftDelta > swingThreshold && rightDelta > swingThreshold)
        {
            swingCount++;
            if (swingCount >= 2) // 連續兩次擺動觸發飛行
            {
                TriggerFlight();
                swingCount = 0;
            }
        }

        leftWristPrevY = leftWrist.position.y;
        rightWristPrevY = rightWrist.position.y;
    }

    void TriggerFlight()
    {
        isFlying = true;
        flightTimer = flightDuration;
        Debug.Log("🚀 手腕擺動偵測到！相機起飛！");
    }

}
