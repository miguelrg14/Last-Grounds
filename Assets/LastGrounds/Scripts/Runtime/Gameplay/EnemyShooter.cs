using UnityEngine;

namespace LastGrounds
{
    /// <summary>
    /// Police zombie: aims at the player and shoots. The bullets fly over the barricade and
    /// only do damage if they hit the player, so they can be dodged. In the original the
    /// shooting code was commented out and the zombie was never spawned.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class EnemyShooter : MonoBehaviour
    {
        [SerializeField] Projectile projectilePrefab;
        [SerializeField, Min(0)] int damage = 10;
        [SerializeField, Min(0f)] float projectileSpeed = 12f;
        [SerializeField, Min(0.1f)] float minInterval = 1.5f;
        [SerializeField, Min(0.1f)] float maxInterval = 3f;
        [SerializeField] Vector2 muzzleOffset = new Vector2(0f, -0.4f);
        [SerializeField] AudioClip shotSound;
        [SerializeField, Range(0f, 1f)] float shotVolume = 0.5f;

        Enemy enemy;
        float timer;

        void Awake()
        {
            enemy = GetComponent<Enemy>();
        }

        void OnEnable()
        {
            timer = Random.Range(minInterval, maxInterval);
        }

        void Update()
        {
            if (!enemy.IsAlive || projectilePrefab == null) return;
            // Only shoot once on screen.
            if (transform.position.y > PlayField.HalfHeight - 0.5f) return;

            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = Random.Range(minInterval, Mathf.Max(minInterval, maxInterval));

            Vector3 origin = transform.position + (Vector3)muzzleOffset;
            PlayerController player = FindFirstObjectByType<PlayerController>();
            Vector2 aim = player != null ? (Vector2)(player.transform.position - origin) : Vector2.down;
            Projectile bullet = PrefabPool.Spawn(projectilePrefab, origin);
            bullet.Launch(aim, projectileSpeed, damage);
            if (shotSound != null) AudioManager.PlaySfx(shotSound, shotVolume, 0.75f);
        }
    }
}
