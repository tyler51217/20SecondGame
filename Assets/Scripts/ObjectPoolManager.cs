using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPoolManager : MonoBehaviour
{

    private ObjectPool<GameObject> pool;
    public GameObject projectilePrefab;

    public Transform bossPosition;
    public Transform playerPosition;

    private int randomAttack;

    private Vector2[] bossAttack1Velocities;
    private Vector2[] bossAttack2Velocities;
    private Vector2[] bossAttack3Velocities;

    private void Awake()
    {
        pool = new ObjectPool<GameObject>(
            createFunc: CreateItem,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,
            defaultCapacity: 40,
            maxSize: 100
            );
    }

    private void Start()
    {
        float  up = 10;
        float down = -10;
        float left = -10;
        float right = 10;

        //make these scriptable objects, if i have time
        bossAttack1Velocities = new Vector2[8];
        bossAttack1Velocities[0] = new Vector2(10, 10);
        bossAttack1Velocities[1] = new Vector2(-10, 10);
        bossAttack1Velocities[2] = new Vector2(10, -10);
        bossAttack1Velocities[3] = new Vector2(-10, -10);
        bossAttack1Velocities[4] = new Vector2(0, 10);
        bossAttack1Velocities[5] = new Vector2(0, -10);
        bossAttack1Velocities[6] = new Vector2(left, 0);
        bossAttack1Velocities[7] = new Vector2(right, 0);


        bossAttack2Velocities = new Vector2[12];
        bossAttack2Velocities[0] = new Vector2(left, down);
        bossAttack2Velocities[1] = new Vector2(0, down);
        bossAttack2Velocities[2] = new Vector2(right, down);

        bossAttack2Velocities[3] = new Vector2(left, down);
        bossAttack2Velocities[4] = new Vector2(left, 0);
        bossAttack2Velocities[5] = new Vector2(left, up);

        bossAttack2Velocities[6] = new Vector2(left, up);
        bossAttack2Velocities[7] = new Vector2(0, up);
        bossAttack2Velocities[8] = new Vector2(right, up);

        bossAttack2Velocities[9] = new Vector2(right, up);
        bossAttack2Velocities[10] = new Vector2(right, 0);
        bossAttack2Velocities[11] = new Vector2(right, down);


        bossAttack3Velocities = new Vector2[41]; 
        bossAttack3Velocities[0] = new Vector2(0, down);
        bossAttack3Velocities[1] = new Vector2(1, down);
        bossAttack3Velocities[2] = new Vector2(2, down);
        bossAttack3Velocities[3] = new Vector2(3, down);
        bossAttack3Velocities[4] = new Vector2(4, down);
        bossAttack3Velocities[5] = new Vector2(5, down);
        bossAttack3Velocities[6] = new Vector2(6, down);
        bossAttack3Velocities[7] = new Vector2(7, down);
        bossAttack3Velocities[8] = new Vector2(8, down);
        bossAttack3Velocities[9] = new Vector2(9, down);
        bossAttack3Velocities[10] = new Vector2(right, down);

        bossAttack3Velocities[11] = new Vector2(right, -9);
        bossAttack3Velocities[12] = new Vector2(right, -8);
        bossAttack3Velocities[13] = new Vector2(right, -7);
        bossAttack3Velocities[14] = new Vector2(right, -6);
        bossAttack3Velocities[15] = new Vector2(right, -5);
        bossAttack3Velocities[16] = new Vector2(right, -4);
        bossAttack3Velocities[17] = new Vector2(right, -3);
        bossAttack3Velocities[18] = new Vector2(right, -2);
        bossAttack3Velocities[19] = new Vector2(right, -1);
        bossAttack3Velocities[20] = new Vector2(right, 0);
        
        bossAttack3Velocities[21] = new Vector2(right, 1);
        bossAttack3Velocities[22] = new Vector2(right, 2);
        bossAttack3Velocities[23] = new Vector2(right, 3);
        bossAttack3Velocities[24] = new Vector2(right, 4);
        bossAttack3Velocities[25] = new Vector2(right, 5);
        bossAttack3Velocities[26] = new Vector2(right, 6);
        bossAttack3Velocities[27] = new Vector2(right, 7);
        bossAttack3Velocities[28] = new Vector2(right, 8);
        bossAttack3Velocities[29] = new Vector2(right, 9);
        bossAttack3Velocities[30] = new Vector2(right, up);
        
        bossAttack3Velocities[31] = new Vector2(9, up);
        bossAttack3Velocities[32] = new Vector2(8, up);
        bossAttack3Velocities[33] = new Vector2(7, up);
        bossAttack3Velocities[34] = new Vector2(6, up);
        bossAttack3Velocities[35] = new Vector2(5, up);
        bossAttack3Velocities[36] = new Vector2(4, up);
        bossAttack3Velocities[37] = new Vector2(3, up);
        bossAttack3Velocities[38] = new Vector2(2, up);
        bossAttack3Velocities[39] = new Vector2(1, up);
        bossAttack3Velocities[40] = new Vector2(0, up);
    }

    private GameObject CreateItem()
    {
        GameObject gameObject = Instantiate(projectilePrefab);
        

        return gameObject;

    }

    private void OnGet(GameObject gameObject)
    {
        gameObject.SetActive(true);
    }

    private void OnRelease(GameObject gameObject)
    {
        gameObject.SetActive(false);
    }

    private void OnDestroyItem(GameObject gameObject)
    {
        Destroy(gameObject);
    }

    private IEnumerator ReturnAfter(GameObject gameObject, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        pool.Release(gameObject);
    }

    public IEnumerator BossAttack(float seconds) 
    {
        randomAttack = Random.Range(0,5); //5 different attacks

        if (randomAttack == 0) 
        {
            BossController.bossCooldown = 2f;
            for (int i = 0; i < bossAttack1Velocities.Length; i++)
            {
                GameObject gameObject = pool.Get();
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = bossAttack1Velocities[i];
                gameObject.transform.position = bossPosition.transform.position;
                StartCoroutine(ReturnAfter(gameObject, 3f));
            }
            
            
        }
        else if(randomAttack == 1)
        {
            BossController.bossCooldown = 2.4f;
            for (int i = 0; i < bossAttack2Velocities.Length; i++)
            {
                GameObject gameObject = pool.Get();
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = bossAttack2Velocities[i];
                gameObject.transform.position = bossPosition.transform.position;

                if ((i + 1) % 3 == 0) 
                {

                    yield return new WaitForSeconds(0.3f);

                }

                StartCoroutine(ReturnAfter(gameObject, 3f));

            }
            
        }

        else if(randomAttack == 2)
        {
            BossController.bossCooldown = 4f;
            for (int i = 0; i < bossAttack3Velocities.Length; i++)
            {
                GameObject gameObject = pool.Get();
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = bossAttack3Velocities[i];
                gameObject.transform.position = bossPosition.transform.position;
                StartCoroutine(ReturnAfter(gameObject, 3f));

                if (i % 2 == 0)
                {
                    gameObject.GetComponent<Rigidbody2D>().linearVelocityX = bossAttack3Velocities[i].x * -1;
                    yield return new WaitForSeconds(0.1f);
                }

            }
            
        }

        else if (randomAttack == 3)
        {
            BossController.bossCooldown = 4f;
            for (int i = 0; i < bossAttack3Velocities.Length; i++)
            {
                GameObject gameObject = pool.Get();
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = bossAttack3Velocities[i];
                gameObject.transform.position = bossPosition.transform.position;
                StartCoroutine(ReturnAfter(gameObject, 3f));

                if (i % 2 == 0)
                {
                    gameObject.GetComponent<Rigidbody2D>().linearVelocityX = bossAttack3Velocities[i].x * -1;
                }
            }
            
        }

        else if(randomAttack == 4)
        {
            BossController.bossCooldown = 4f;
            for (int i = 0; i < 10; i++)
            {
                GameObject gameObject = pool.Get();
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = playerPosition.position - bossPosition.position;
                gameObject.transform.position = bossPosition.transform.position;
                yield return new WaitForSeconds(0.3f);
                StartCoroutine(ReturnAfter(gameObject, 3f));
            }
            
        }

    }

}
