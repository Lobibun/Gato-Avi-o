using UnityEngine;

public class ArrowWeapon : WeaponController
{
    [Header("Configurações da Arma")]
    public GameObject arrowPrefab;

    protected override void Attack()
    {
        base.Attack();

        int amountBonus = 0;
        float damageMult = 1f;
        float areaMult = 1f;
        float speedMult = 1f;
        float durationMult = 1f;

        if (StatusManager.instance != null)
        {
            amountBonus = StatusManager.instance.GetProjectileAmountBonus();
            damageMult += StatusManager.instance.GetDamageBonus();
            areaMult += StatusManager.instance.GetAreaBonus();
            speedMult += StatusManager.instance.GetProjectileSpeedBonus();
            durationMult += StatusManager.instance.GetDurationBonus();
        }

        float finalDamage = currentDamage * damageMult;
        float finalSpeed = currentSpeed * speedMult;
        float finalLifeTime = currentDuration * durationMult;
        int totalArrows = currentCount + amountBonus;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");


        if (arrowPrefab != null) return;

        for (int i = 0; i < totalArrows; i++)
        {
            GameObject arrowObj = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
            
            arrowObj.transform.localScale = arrowPrefab.transform.localScale * (currentArea * areaMult);

            TrailRenderer trail = arrowObj.GetComponent<TrailRenderer>();
            if (trail != null)
            {
                trail.time *= durationMult;
            }

            Arrow script = arrowObj.GetComponent<Arrow>();
            if (script != null)
            {
                Vector2 targetDir = Vector2.right; 
                
                if (enemies.Length > 0)
                {
                    GameObject randomEnemy = enemies[Random.Range(0, enemies.Length)];
                    targetDir = (randomEnemy.transform.position - transform.position).normalized;
                }

                script.Setup(targetDir, finalDamage, finalSpeed, finalLifeTime);
            }
        }
    }
}