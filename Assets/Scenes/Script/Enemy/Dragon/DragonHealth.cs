using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DragonHealth : MonoBehaviour
{
    [Header("体力設定")]
    [SerializeField] private int maxHP = 100;
    [SerializeField] private int damage = 10;

    [Header("体力UI")]
    [SerializeField] private Image hpFill;
    [SerializeField] private GameObject hpPanel;

    [Header("衝突判定")]
    [SerializeField] private Collider[] dragonColliders;

    [Header("HP演出")]
    [SerializeField] private float hpDecreaseSpeed = 200.0f;

    [Header("HP表示設定")]
    [SerializeField] private float hpDisplayTime = 3.0f;

    private Coroutine hideHPCoroutine;

    private float targetWidth;
    private Coroutine hpCoroutine;

    private int currentHP;
    private RectTransform fillRect;
    private float maxFillWidth;

    private bool isDefeated;

    // 前回接触していたか
    private bool wasHit = false;

    private void Start()
    {
        maxHP = Mathf.Max(1, maxHP);
        currentHP = maxHP;

        if (hpFill != null)
        {
            fillRect = hpFill.GetComponent<RectTransform>();
            maxFillWidth = fillRect.rect.width;
            targetWidth = maxFillWidth;
        }

        // 最初はHPバーを非表示にする
        if (hpPanel != null)
        {
            hpPanel.SetActive(false);
        }

        UpdateHPUI();
    }

    private void FixedUpdate()
    {
        if (isDefeated) return;

        GameObject ball = GameObject.FindGameObjectWithTag("Ball");

        if (ball == null) return;

        Collider ballCollider = ball.GetComponent<Collider>();

        if (ballCollider == null) return;

        bool isHit = false;

        foreach (Collider dragonCollider in dragonColliders)
        {
            if (dragonCollider == null) continue;

            if (Physics.ComputePenetration(
                ballCollider,
                ball.transform.position,
                ball.transform.rotation,
                dragonCollider,
                dragonCollider.transform.position,
                dragonCollider.transform.rotation,
                out Vector3 direction,
                out float distance))
            {
                isHit = true;
                break;
            }
        }

        // 接触した瞬間だけダメージ
        if (isHit && !wasHit)
        {
            TakeDamage(damage);
        }

        wasHit = isHit;
    }

    private void TakeDamage(int value)
    {
        if (isDefeated) return;

        currentHP = Mathf.Max(0, currentHP - value);

        Debug.Log("ドラゴンの残りHP：" + currentHP);

        // HPバーを表示
        if (hpPanel != null)
        {
            hpPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("HP Panelが設定されていません！");
        }

        // 前の非表示処理を停止
        if (hideHPCoroutine != null)
        {
            StopCoroutine(hideHPCoroutine);
        }

        // HPバーの減少演出
        UpdateHPUI();

        // 指定時間後に非表示
        if (currentHP > 0)
        {
            hideHPCoroutine = StartCoroutine(HideHPAfterTime());
        }

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private IEnumerator HideHPAfterTime()
    {
        yield return new WaitForSeconds(hpDisplayTime);

        if (hpPanel != null)
        {
            hpPanel.SetActive(false);
        }

        hideHPCoroutine = null;
    }
    private void UpdateHPUI()
    {
        if (fillRect == null) return;

        float ratio = (float)currentHP / maxHP;

        // 目標となるHPバーの幅を計算
        targetWidth = maxFillWidth * ratio;

        // 前の演出があれば停止
        if (hpCoroutine != null)
        {
            StopCoroutine(hpCoroutine);
        }

        // 徐々にHPバーを減らす
        hpCoroutine = StartCoroutine(DecreaseHPBar());
    }

    private IEnumerator DecreaseHPBar()
    {
        while (Mathf.Abs(fillRect.sizeDelta.x - targetWidth) > 0.1f)
        {
            float currentWidth = fillRect.sizeDelta.x;

            float newWidth = Mathf.MoveTowards(
                currentWidth,
                targetWidth,
                hpDecreaseSpeed * Time.deltaTime
            );

            fillRect.sizeDelta = new Vector2(
                newWidth,
                fillRect.sizeDelta.y
            );

            yield return null;
        }

        // 最後に正確な幅に合わせる
        fillRect.sizeDelta = new Vector2(
            targetWidth,
            fillRect.sizeDelta.y
        );

        hpCoroutine = null;
    }

    private void Die()
    {
        isDefeated = true;

        if (hideHPCoroutine != null)
        {
            StopCoroutine(hideHPCoroutine);
        }

        if (hpPanel != null)
        {
            hpPanel.SetActive(false);
        }

        Debug.Log("ドラゴンを倒した！");
        Destroy(gameObject);
    }
}