using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonWind : MonoBehaviour
{
    [Header("竜巻の設定")]
    [SerializeField] private GameObject tornadoPrefab;
    [SerializeField] private Transform orbitCenter;
    [SerializeField] private float orbitRadius = 3.0f;

    [Header("周回の傾き設定")]
    [SerializeField] private float orbitTiltAngle = 30.0f;

    [Header("回転の設定")]
    [SerializeField] private float rotationSpeed = 90.0f;

    // 第1攻撃の周回竜巻
    private List<GameObject> orbitTornadoes = new List<GameObject>();

    // 第1攻撃の竜巻ごとの回転角度
    private List<float> orbitAngles = new List<float>();

    // すべての竜巻を管理するリスト
    private List<GameObject> currentTornadoes = new List<GameObject>();

    [Header("第2攻撃")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 1.0f;
    [SerializeField] private float tornadoSpeed = 3.0f;
    [SerializeField] private int tornadoCount = 4;

    private Coroutine tornadoShotCoroutine;

    [Header("竜巻の消滅設定")]
    [SerializeField] private float fadeDuration = 2.0f;


    // 第1攻撃開始
    public void StartWind()
    {
        if (orbitTornadoes.Count > 0) return;

        if (orbitCenter == null || tornadoPrefab == null)
        {
            Debug.LogError("OrbitCenterまたはTornadoPrefabが設定されていません。");
            return;
        }

        // 竜巻を4つ生成
        for (int i = 0; i < 4; i++)
        {
            // 4つの竜巻を等間隔に配置する角度
            float angle = i * 360.0f / 4;

            GameObject tornado = Instantiate(
                tornadoPrefab,
                orbitCenter.position,
                Quaternion.identity
            );

            // 管理リストに登録
            currentTornadoes.Add(tornado);
            orbitTornadoes.Add(tornado);

            // 初期角度を保存
            orbitAngles.Add(angle);

            // 風の中心を設定
            TornadoController controller =
                tornado.GetComponent<TornadoController>();

            if (controller != null)
            {
                controller.SetWindCenter(orbitCenter);
            }
        }

        // 生成直後に正しい位置へ配置
        UpdateOrbitPositions();
    }


    // 第1攻撃の竜巻を周回させる
    private void Update()
    {
        // 竜巻の位置を更新
        UpdateOrbitPositions();

        // 回転角度を更新
        for (int i = 0; i < orbitAngles.Count; i++)
        {
            orbitAngles[i] += rotationSpeed * Time.deltaTime;

            if (orbitAngles[i] >= 360.0f)
            {
                orbitAngles[i] -= 360.0f;
            }
        }
    }


    // 傾いた円周上の位置を計算する
    private void UpdateOrbitPositions()
    {
        if (orbitCenter == null) return;

        // Inspectorで設定したX軸の傾きを適用
        Quaternion tiltRotation = Quaternion.Euler(
            orbitTiltAngle,
            0.0f,
            0.0f
        );

        for (int i = 0; i < orbitTornadoes.Count; i++)
        {
            GameObject tornado = orbitTornadoes[i];

            if (tornado == null) continue;

            float radian = orbitAngles[i] * Mathf.Deg2Rad;

            // 水平な円周上の位置
            Vector3 offset = new Vector3(
                Mathf.Cos(radian) * orbitRadius,
                0.0f,
                Mathf.Sin(radian) * orbitRadius
            );

            // 円周全体をX軸方向に傾ける
            offset = tiltRotation * offset;

            // 竜巻の位置を更新
            tornado.transform.position =
                orbitCenter.position + offset;
        }
    }


    // 第1攻撃終了
    public void EndWind()
    {
        EndAllTornadoes();
    }


    // 第2攻撃開始
    public void StartSecondAttack()
    {
        if (tornadoShotCoroutine != null) return;

        if (firePoint == null || tornadoPrefab == null)
        {
            Debug.LogError("FirePointまたはTornadoPrefabが設定されていません。");
            return;
        }

        tornadoShotCoroutine = StartCoroutine(FireTornado());
    }


    // 竜巻を一定間隔で発射
    private IEnumerator FireTornado()
    {
        for (int i = 0; i < tornadoCount; i++)
        {
            // 前方を基準に左右30度のランダムな角度を取得
            float randomAngle = Random.Range(-30.0f, 30.0f);

            Vector3 direction = Quaternion.Euler(
                0.0f,
                randomAngle,
                0.0f
            ) * transform.forward;

            // 水平方向に整える
            direction.y = 0.0f;
            direction.Normalize();

            // 第1攻撃と同じ傾斜角度を適用
            Quaternion tiltRotation = Quaternion.Euler(
                orbitTiltAngle,
                0.0f,
                0.0f
            );

            direction = tiltRotation * direction;
            direction.Normalize();

            // 竜巻を生成
            GameObject tornado = Instantiate(
                tornadoPrefab,
                firePoint.position,
                Quaternion.LookRotation(direction)
            );

            currentTornadoes.Add(tornado);

            TornadoController controller =
                tornado.GetComponent<TornadoController>();

            if (controller != null)
            {
                controller.SetWindCenter(tornado.transform);
            }

            StartCoroutine(MoveTornado(tornado, direction));

            yield return new WaitForSeconds(fireInterval);
        }

        tornadoShotCoroutine = null;
    }


    // 第2攻撃の竜巻を直進させる
    private IEnumerator MoveTornado(GameObject tornado, Vector3 direction)
    {
        // 発射後は方向を変えずに直進
        while (tornado != null)
        {
            tornado.transform.position +=
                direction * tornadoSpeed * Time.deltaTime;

            yield return null;
        }
    }


    // 第2攻撃終了
    public void EndSecondAttack()
    {
        EndAllTornadoes();
    }


    // すべての竜巻を終了させる
    private void EndAllTornadoes()
    {
        // 周回を停止
        orbitTornadoes.Clear();
        orbitAngles.Clear();

        // 竜巻の生成を停止
        if (tornadoShotCoroutine != null)
        {
            StopCoroutine(tornadoShotCoroutine);
            tornadoShotCoroutine = null;
        }

        // すべての竜巻をフェードアウト
        foreach (GameObject tornado in currentTornadoes)
        {
            if (tornado != null)
            {
                StartCoroutine(FadeOutTornado(tornado));
            }
        }

        // 管理リストを空にする
        currentTornadoes.Clear();
    }


    // 竜巻を徐々に小さくして消す
    private IEnumerator FadeOutTornado(GameObject tornado)
    {
        Vector3 startScale = tornado.transform.localScale;

        float elapsedTime = 0.0f;

        while (elapsedTime < fadeDuration)
        {
            if (tornado == null) yield break;

            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / fadeDuration
            );

            tornado.transform.localScale = Vector3.Lerp(
                startScale,
                Vector3.zero,
                progress
            );

            yield return null;
        }

        if (tornado != null)
        {
            Destroy(tornado);
        }
    }
}