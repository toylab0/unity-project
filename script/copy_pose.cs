using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class copy_pose : MonoBehaviour
{
    [Header("Avatar")]
    public Animator avatarAnimator;

    [Header("Mirror UI")]
    public Image poseImage;
    public TextMeshProUGUI hintText;
    public Sprite[] poseSprites;          // 三張姿勢圖片（Inspector 拖入）

    [Header("Error Dialog")]
    public GameObject errorDialog;
    public TextMeshProUGUI errorText;
    public Button retryButton;

    [Header("Settings")]
    public float holdDuration = 2f;       // 需要保持動作幾秒才算過關

    private int currentStage = 0;
    private float holdTimer = 0f;
    private bool isWaitingForRetry = false;
    private Coroutine failCoroutine;

    private string[] poseNames = { "雙手舉高", "雙手放腰下", "右手舉高" };

    // ─── 骨骼快取 ────────────────────────────────────
    private Transform head;
    private Transform hip;
    private Transform leftWrist;
    private Transform rightWrist;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 取得骨骼 Transform
        head = avatarAnimator.GetBoneTransform(HumanBodyBones.Head);
        hip = avatarAnimator.GetBoneTransform(HumanBodyBones.Hips);
        leftWrist = avatarAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
        rightWrist = avatarAnimator.GetBoneTransform(HumanBodyBones.RightHand);

        retryButton.onClick.AddListener(OnRetryClicked);
        errorDialog.SetActive(false);
        LoadStage(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (isWaitingForRetry || currentStage >= poseNames.Length) return;

        if (CheckPose(currentStage))
        {
            // 動作符合，開始累積保持時間
            holdTimer += Time.deltaTime;
            hintText.text = $"保持動作... {holdDuration - holdTimer:F1} 秒";

            // 停止失敗倒數（因為已經做對了）
            if (failCoroutine != null)
            {
                StopCoroutine(failCoroutine);
                failCoroutine = null;
            }

            if (holdTimer >= holdDuration)
            {
                StageCleared();
            }
        }
        else
        {
            // 動作不符合，重置保持時間
            if (holdTimer > 0f)
            {
                holdTimer = 0f;
                hintText.text = $"關卡 {currentStage + 1}：請擺出「{poseNames[currentStage]}」";

                // 重新開始失敗倒數
                if (failCoroutine != null) StopCoroutine(failCoroutine);
                failCoroutine = StartCoroutine(PoseFailTimeout());
            }
        }
    }

    // ─── 姿勢判斷 ────────────────────────────────────
    bool CheckPose(int stage)
    {
        switch (stage)
        {
            case 0: // 雙手舉高過頭
                return leftWrist.position.y > head.position.y &&
                       rightWrist.position.y > head.position.y;

            case 1: // 雙手放腰部以下
                return leftWrist.position.y < hip.position.y &&
                       rightWrist.position.y < hip.position.y;

            case 2: // 只有右手舉高，左手不超過頭
                return rightWrist.position.y > head.position.y &&
                       leftWrist.position.y < head.position.y;

            default: return false;
        }
    }

    // ─── 關卡流程 ────────────────────────────────────
    void LoadStage(int stage)
    {
        currentStage = stage;
        holdTimer = 0f;
        isWaitingForRetry = false;

        if (stage < poseSprites.Length)
            poseImage.sprite = poseSprites[stage];

        hintText.text = $"關卡 {stage + 1}：請擺出「{poseNames[stage]}」";

        // 開始失敗倒數計時
        if (failCoroutine != null) StopCoroutine(failCoroutine);
        failCoroutine = StartCoroutine(PoseFailTimeout());
    }

    void StageCleared()
    {
        if (failCoroutine != null)
        {
            StopCoroutine(failCoroutine);
            failCoroutine = null;
        }

        int next = currentStage + 1;

        if (next >= poseNames.Length)
        {
            // 全部通關
            hintText.text = "🎉 全部動作完成！";
            poseImage.gameObject.SetActive(false);
        }
        else
        {
            LoadStage(next);
        }
    }

    // ─── 失敗處理 ────────────────────────────────────
    IEnumerator PoseFailTimeout()
    {
        yield return new WaitForSeconds(5f);  // 給 5 秒做動作

        if (!CheckPose(currentStage))
        {
            ShowErrorDialog();
        }

        failCoroutine = null;
    }

    void ShowErrorDialog()
    {
        isWaitingForRetry = true;
        errorDialog.SetActive(true);
        errorText.text = $"動作「{poseNames[currentStage]}」不正確\n請再試一次！";
    }

    void OnRetryClicked()
    {
        errorDialog.SetActive(false);
        LoadStage(currentStage);  // 重新載入同一關
    }

}
