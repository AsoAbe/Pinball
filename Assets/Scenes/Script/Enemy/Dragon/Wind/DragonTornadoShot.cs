using System.Collections;
using UnityEngine;

public class DragonTornadoShot : MonoBehaviour
{
    [Header("竜巻の設定")]
    [SerializeField] private GameObject tornadoPrefab;
    [SerializeField] private Transform firePoint;

    [Header("発射設定")]
    [SerializeField] private float fireInterval = 1.0f;
    [SerializeField] private float tornadoSpeed = 5.0f;
    [SerializeField] private int tornadoCount = 4;

    [Header("攻撃対象")]
    [SerializeField] private Transform ball;

    private Coroutine fireCoroutine;

    public void StartTornadoShot()
    {
        if (fireCoroutine != null) return;

        fireCoroutine = StartCoroutine(FireTornado());
    }

    private IEnumerator FireTornado()
    {
        for (int i = 0; i < tornadoCount; i++)
        {
            if (ball == null) break;

            // 発射時点のボールの方向を計算
            Vector3 direction = ball.position - firePoint.position;
            direction.y = 0.0f;

            if (direction.sqrMagnitude < 0.001f) break;

            direction.Normalize();

            // 竜巻を生成
            GameObject tornado = Instantiate(
                tornadoPrefab,
                firePoint.position,
                Quaternion.LookRotation(direction)
            );

            //// 竜巻に進行方向と速度を渡す
            //TornadoProjectile projectile =
            //    tornado.GetComponent<TornadoProjectile>();

            //if (projectile != null)
            //{
            //    projectile.Launch(direction, tornadoSpeed);
            //}

            // 次の発射まで待機
            yield return new WaitForSeconds(fireInterval);
        }

        fireCoroutine = null;
    }

    public void EndTornadoShot()
    {
        if (fireCoroutine != null)
        {
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }
    }
}