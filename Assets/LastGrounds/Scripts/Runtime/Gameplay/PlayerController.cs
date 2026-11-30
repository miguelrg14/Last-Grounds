using System;
using UnityEngine;

namespace LastGrounds
{
    /// <summary>
    /// Moves the survivor left/right behind the barricade and fires upwards.
    /// Weapon switching existed in the original only as commented-out code; it works here.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] WeaponData[] weapons = new WeaponData[0];

        [Tooltip("World units per second (original: 2.5 px per frame).")]
        [SerializeField, Min(0f)] float moveSpeed = 9.375f;
        [SerializeField] float minX = -3f;
        [SerializeField] float maxX = 3f;
        [SerializeField] Vector2 muzzleOffset = new Vector2(0f, 0.45f);
        [SerializeField] AudioClip switchSound;

        [Header("Getting shot (police zombie)")]
        [SerializeField] AudioClip hurtSound;
        [SerializeField] Color hurtColor = new Color(1f, 0.35f, 0.35f, 1f);
        [SerializeField, Min(0f)] float hurtFlashTime = 0.15f;

        public event Action<WeaponData, int> WeaponChanged;

        SpriteRenderer spriteRenderer;
        int weaponIndex;
        float nextShotTime;
        float touchHorizontal;
        bool touchFiring;
        float hurtTimer;

        public WeaponData CurrentWeapon { get { return weapons.Length > 0 ? weapons[weaponIndex] : null; } }
        public int WeaponIndex { get { return weaponIndex; } }
        public int WeaponCount { get { return weapons.Length; } }

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            Equip(0, false);
        }

        /// <summary>
        /// Hit by a police bullet. The barricade bar is the survivors' defence, so the
        /// damage goes there; shots only count when they actually hit the player.
        /// </summary>
        public void TakeHit(int damage)
        {
            spriteRenderer.color = hurtColor;
            hurtTimer = hurtFlashTime;
            if (hurtSound != null) AudioManager.PlaySfx(hurtSound, 0.8f, 1.2f);
            Barricade barricade = Barricade.Instance;
            if (barricade != null) barricade.TakeDamage(damage);
        }

        void Update()
        {
            if (hurtTimer > 0f)
            {
                hurtTimer -= Time.deltaTime;
                if (hurtTimer <= 0f) spriteRenderer.color = Color.white;
            }

            GameManager gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying) return;

            Move();
            HandleWeaponSwitch();
            HandleFire();
        }

        /// <summary>Touch controls: -1 / 0 / 1 from the arrow buttons, and FIRE held. Independent.</summary>
        public void SetTouchInput(float horizontal, bool firing)
        {
            touchHorizontal = Mathf.Clamp(horizontal, -1f, 1f);
            touchFiring = firing;
        }

        /// <summary>Weapon buttons of the touch controls.</summary>
        public void SelectWeapon(int index)
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying) return;
            if (index >= 0 && index < weapons.Length) Equip(index, true);
        }

        void Move()
        {
            float input = touchHorizontal != 0f ? touchHorizontal : GameInput.Horizontal();
            if (input == 0f) return;
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x + input * moveSpeed * Time.deltaTime, minX, maxX);
            transform.position = position;
        }

        void HandleWeaponSwitch()
        {
            if (weapons.Length < 2) return;
            int slot = GameInput.WeaponSlot();
            if (slot >= 0 && slot < weapons.Length) Equip(slot, true);
            else if (GameInput.NextWeapon()) Equip((weaponIndex + 1) % weapons.Length, true);
            else if (GameInput.PreviousWeapon()) Equip((weaponIndex - 1 + weapons.Length) % weapons.Length, true);
        }

        void HandleFire()
        {
            WeaponData weapon = CurrentWeapon;
            if (weapon == null || weapon.projectilePrefab == null) return;

            // Holding the FIRE button fires every weapon at its own rate.
            bool wantsToFire = touchFiring || (weapon.automatic ? GameInput.FireHeld() : GameInput.FirePressed());
            if (!wantsToFire || Time.time < nextShotTime) return;
            nextShotTime = Time.time + weapon.cooldown;

            Vector3 origin = transform.position + (Vector3)muzzleOffset;
            Projectile bullet = PrefabPool.Spawn(weapon.projectilePrefab, origin);
            bullet.Launch(Vector2.up, weapon.projectileSpeed, weapon.damage, weapon.damageFar, weapon.falloffStart, weapon.falloffEnd);
            if (weapon.shotSound != null) AudioManager.PlaySfx(weapon.shotSound, weapon.shotVolume, weapon.shotPitch);
        }

        void Equip(int index, bool playSound)
        {
            if (weapons.Length == 0) return;
            if (playSound && index == weaponIndex) return;
            WeaponData weapon = weapons[Mathf.Clamp(index, 0, weapons.Length - 1)];
            if (weapon == null)
            {
                Debug.LogError("[Last Grounds] Weapon slot " + index + " is empty. Run 'Last Grounds > Rebuild Project'.", this);
                return;
            }
            weaponIndex = Mathf.Clamp(index, 0, weapons.Length - 1);
            if (weapon.playerSprite != null) spriteRenderer.sprite = weapon.playerSprite;
            // Small grace so switching is not a way to bypass the shotgun's fire rate.
            nextShotTime = Mathf.Max(nextShotTime, Time.time + 0.1f);
            if (playSound && switchSound != null) AudioManager.PlaySfx(switchSound, 0.4f, 1.6f);
            if (WeaponChanged != null) WeaponChanged(weapon, weaponIndex);
        }
    }
}
