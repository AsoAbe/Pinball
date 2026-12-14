using TMPro;
using UnityEngine;
using System.Collections;

public class ScoreUI : MonoBehaviour
{
    [Header("各桁のリール（左から右へ8個）")]
    [SerializeField] private TextMeshProUGUI[] numberRollTexts;

    [Header("回転設定")]
    [SerializeField] private float digitHeight = 41.39648f;
    [SerializeField] private float verticalOffset = -3.0f;
    [SerializeField] private float rollDuration = 0.2f;
    [SerializeField] private float stepInterval = 0.05f;

    [Header("スコア加算設定")]
    [SerializeField] private int scoreStep = 100;

    private const int DIGIT_COUNT = 8;
    private const int NUMBER_CYCLE = 10;

    // 現在画面に表示しているスコア
    private int displayedScore = 0;

    // 各桁の現在位置
    private int[] currentIndices = new int[DIGIT_COUNT];

    private Coroutine rollCoroutine;

    private void Start()
    {
        if (ScoreManager.Instance == null) return;

        displayedScore = ScoreManager.Instance.Score;

        // 0～9を2周分並べる
        string numberText =
            "0\n1\n2\n3\n4\n5\n6\n7\n8\n9\n" +
            "0\n1\n2\n3\n4\n5\n6\n7\n8\n9";

        for (int i = 0; i < DIGIT_COUNT; i++)
        {
            if (numberRollTexts[i] == null) continue;

            numberRollTexts[i].text = numberText;
            numberRollTexts[i].alignment =
                TextAlignmentOptions.Top;

            // 初期スコアの数字を取得
            int digit = GetDigit(displayedScore, i);

            currentIndices[i] = digit;

            SetRollPosition(i, digit);
        }
    }

    private void Update()
    {
        if (ScoreManager.Instance == null) return;

        int currentScore = ScoreManager.Instance.Score;

        if (currentScore != displayedScore &&
            rollCoroutine == null)
        {
            rollCoroutine = StartCoroutine(
                RollScore(currentScore)
            );
        }
    }

    /// <summary>
    /// スコアを指定した点数ずつ進める
    /// </summary>
    private IEnumerator RollScore(int targetScore)
    {
        // スコアが減った場合は表示を即座に更新
        if (targetScore < displayedScore)
        {
            displayedScore = targetScore;

            for (int i = 0; i < DIGIT_COUNT; i++)
            {
                int digit = GetDigit(displayedScore, i);

                currentIndices[i] = digit;

                SetRollPosition(i, digit);
            }

            rollCoroutine = null;
            yield break;
        }

        // 目標スコアまで加算
        while (displayedScore < targetScore)
        {
            int nextScore = Mathf.Min(
                displayedScore + scoreStep,
                targetScore
            );

            yield return StartCoroutine(
                AnimateDigits(nextScore)
            );

            displayedScore = nextScore;

            // 獲得スコアが大きいほど間隔を短くする
            int gainedScore = targetScore - displayedScore + scoreStep;

            float interval = Mathf.Clamp(
                stepInterval * 100.0f / gainedScore,
                0.005f,
                stepInterval
            );

            yield return new WaitForSeconds(interval);
        }

        rollCoroutine = null;
    }

    /// <summary>
    /// 各桁のリールを回転させる
    /// </summary>
    private IEnumerator AnimateDigits(int targetScore)
    {
        int[] startIndices = new int[DIGIT_COUNT];
        int[] targetIndices = new int[DIGIT_COUNT];

        // 回転開始位置と終了位置を計算
        for (int i = 0; i < DIGIT_COUNT; i++)
        {
            startIndices[i] = currentIndices[i];

            int currentDigit = GetDigit(displayedScore, i);
            int targetDigit = GetDigit(targetScore, i);

            // 次の同じ数字までの移動量
            int difference =
                (targetDigit - currentDigit + NUMBER_CYCLE)
                % NUMBER_CYCLE;

            targetIndices[i] =
                currentIndices[i] + difference;
        }

        float elapsedTime = 0.0f;

        // 回転アニメーション
        while (elapsedTime < rollDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / rollDuration
            );

            float easedProgress = Mathf.SmoothStep(
                0.0f,
                1.0f,
                progress
            );

            for (int i = 0; i < DIGIT_COUNT; i++)
            {
                float index = Mathf.Lerp(
                    startIndices[i],
                    targetIndices[i],
                    easedProgress
                );

                SetRollPosition(i, index);
            }

            yield return null;
        }

        // 回転終了後、位置を確定
        for (int i = 0; i < DIGIT_COUNT; i++)
        {
            int digit = GetDigit(targetScore, i);

            // 次の回転に備えて最初の同じ数字へ戻す
            currentIndices[i] = digit;

            SetRollPosition(i, digit);
        }
    }

    /// <summary>
    /// スコアから指定した桁の数字を取得
    /// i = 0が一番左
    /// </summary>
    private int GetDigit(int score, int i)
    {
        string scoreString = score.ToString("D8");

        return scoreString[i] - '0';
    }

    /// <summary>
    /// リールの位置を変更する
    /// </summary>
    private void SetRollPosition(int i, float index)
    {
        if (numberRollTexts[i] == null) return;

        RectTransform rect =
            numberRollTexts[i].rectTransform;

        rect.anchoredPosition = new Vector2(
            0.0f,
            index * digitHeight + verticalOffset
        );
    }
}