using UnityEngine;

namespace LastGrounds
{
    /// <summary>
    /// Bullet fired by the player (hits zombies) or by the police zombie (hits the player;
    /// it flies over the barricade, so it can be dodged). Uses a swept box cast each frame so
    /// fast bullets never tunnel through a target. Damage can drop with distance (shotgun).
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        public enum Team { Player, Enemy }

        [SerializeField] Team team = Team.Player;
        [SerializeField] Vector2 hitboxSize = new Vector2(0.125f, 0.125f);
        [SerializeField] Vector2 hitboxOffset = Vector2.zero;

        Vector2 direction = Vector2.up;
        float speed;
        int nearDamage;
        int farDamage;
        float falloffStart;
        float falloffEnd;
        float travelled;
        bool live;

        public void Launch(Vector2 dir, float projectileSpeed, int damage)
        {
            Launch(dir, projectileSpeed, damage, -1, 0f, 0f);
        }

        /// <summary>Fires with damage dropping from <paramref name="damage"/> to <paramref name="damageFar"/> between the two distances.</summary>
        public void Launch(Vector2 dir, float projectileSpeed, int damage, int damageFar, float startDistance, float endDistance)
        {
            direction = dir.sqrMagnitude > 0f ? dir.normalized : Vector2.up;
            speed = projectileSpeed;
            nearDamage = damage;
            farDamage = damageFar < 0 ? damage : damageFar;
            falloffStart = startDistance;
            falloffEnd = Mathf.Max(startDistance + 0.01f, endDistance);
            travelled = 0f;
            live = true;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        }

        /// <summary>Damage at the current distance travelled.</summary>
        public int CurrentDamage
        {
            get
            {
                if (farDamage == nearDamage) return nearDamage;
                float t = Mathf.InverseLerp(falloffStart, falloffEnd, travelled);
                return Mathf.RoundToInt(Mathf.Lerp(nearDamage, farDamage, t));
            }
        }

        void OnDisable()
        {
            live = false;
        }

        void Update()
        {
            if (!live) return;

            float distance = speed * Time.deltaTime;
            Vector2 position = transform.position;
            RaycastHit2D[] hits = Physics2D.BoxCastAll(position + hitboxOffset, hitboxSize, 0f, direction, distance);

            for (int i = 0; i < hits.Length; i++)
            {
                if (TryHit(hits[i].collider))
                {
                    Despawn();
                    return;
                }
            }

            position += direction * distance;
            travelled += distance;
            transform.position = position;
            if (Mathf.Abs(position.y) > PlayField.OutOfBoundsY || Mathf.Abs(position.x) > PlayField.HalfWidth + 1f) Despawn();
        }

        bool TryHit(Collider2D other)
        {
            if (team == Team.Player)
            {
                Enemy enemy = other.GetComponentInParent<Enemy>();
                if (enemy == null || !enemy.IsAlive) return false;
                enemy.TakeDamage(CurrentDamage);
                return true;
            }

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return false;
            player.TakeHit(CurrentDamage);
            return true;
        }

        void Despawn()
        {
            live = false;
            PrefabPool.Despawn(gameObject);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = team == Team.Player ? Color.yellow : Color.red;
            Gizmos.DrawWireCube((Vector2)transform.position + hitboxOffset, hitboxSize);
        }
    }
}
