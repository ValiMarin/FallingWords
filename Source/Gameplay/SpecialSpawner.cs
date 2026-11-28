using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialSpawner : MonoBehaviour
{
    [SerializeField] GameObject prefabLong, R_Blocker, L_Blocker, R_Changer, L_Changer;
    [SerializeField] GameObject finish;
    [SerializeField] Barrier[] Barriers;

    public static SpecialSpawner Instance = null;

    public int loopsLong, loopsBlocker, loopsChanger;

    private GameObject blocker, changer;
    private int nrOfbarriers = 1;
    private int rateTimeBarriers, barriersStart = 5, cldLongs, evolveLongsLoops, cldChangers, evolveChangersLoops, cldBlockers, evolveBlockersLoops;

    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        if (LevelsGallery.levelGallery)
        {
            barriersStart = LevelsGallery.startBarriers;
            cldLongs = LevelsGallery.cldLongsWords;
            evolveLongsLoops = LevelsGallery.EvolveLongs;
            cldChangers = LevelsGallery.cldChangersWords;
            evolveChangersLoops = LevelsGallery.EvolveChangers;
            cldBlockers = LevelsGallery.cldlockersWords;
            evolveBlockersLoops = LevelsGallery.EvolveBlockers;
        }
    }

    public IEnumerator spawnLongWords(int cooldown)
    {
        int i = loopsLong;
        while (i > 0)
        {
            Vector2 Pos = new Vector3(transform.position.x, transform.position.y + Screen.height / 10);
            GameObject word = Instantiate(prefabLong, Pos, Quaternion.identity);
            word.transform.SetParent(finish.transform);
            word.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);

            i--;
            yield return new WaitForSeconds(cooldown);
        }

        if (!LevelsGallery.levelGallery)
        {
            if (loopsLong <= 3)
            {
                loopsLong++;
            }
            else if (Spawner.difficultyStep % 5 == 0)
            {
                loopsLong++;
                Debug.Log("Long Increase");
            }
        }
        else
        {
            loopsLong += evolveLongsLoops;
        }
    }

    private IEnumerator spawnChangers(int cooldown)
    {
        int i = loopsChanger;
        while (i > 0)
        {
            float newPosition = Random.Range(0, Screen.width);
            if (newPosition >= Screen.width / 2)
            {
                changer = R_Changer;
            }
            else
            {
                changer = L_Changer;
            }

            Vector2 Pos = new Vector3(newPosition, transform.position.y + Screen.height / 10);
            GameObject word = Instantiate(changer, Pos, Quaternion.identity);
            word.transform.SetParent(finish.transform);
            word.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            i--;
            yield return new WaitForSeconds(cooldown);
        }

        if (!LevelsGallery.levelGallery)
        {
            if (loopsChanger <= 5)
            {
                loopsChanger++;
            }
            else if (Spawner.difficultyStep % 5 == 0)
            {
                loopsChanger++;
                Debug.Log("Changer Increase");
            }
        }
        else
        {
            loopsChanger+= evolveChangersLoops;
        }
    }

    private IEnumerator spawnBlockers(int cooldown)
    {
        int i = loopsBlocker;
        while (i > 0)
        {
            float newPosition = Random.Range(0, Screen.width);
            if (newPosition >= Screen.width / 2)
            {
                blocker = R_Blocker;
            }
            else
            {
                blocker = L_Blocker;
            }

            Vector2 Pos = new Vector3(newPosition, transform.position.y + Screen.height / 10);
            GameObject word = Instantiate(blocker, Pos, Quaternion.identity);
            word.transform.SetParent(finish.transform);
            word.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            i--;
            yield return new WaitForSeconds(cooldown);
        }

        if (!LevelsGallery.levelGallery)
        {
            if (loopsBlocker <= 3)
            {
                loopsBlocker++;
            }
            else if (Spawner.difficultyStep % 5 == 0)
            {
                loopsBlocker++;
                Debug.Log("Blocker Increase");
            }
        }
        else
        {
            loopsBlocker += evolveBlockersLoops;
        }

    }

    public void specializedWords(int rand)
    {
        if (!LevelsGallery.levelGallery)
        {
            if (rand == 0)
            {
                StartCoroutine(spawnLongWords(5));
                if (Spawner.difficultyStep > 4)
                    StartCoroutine(spawnChangers(10));
                if (Spawner.difficultyStep > 6)
                    StartCoroutine(spawnBlockers(15));
            }
            else if (rand == 1)
            {
                StartCoroutine(spawnLongWords(15));
                if (Spawner.difficultyStep > 4)
                    StartCoroutine(spawnChangers(4));
                if (Spawner.difficultyStep > 6)
                    StartCoroutine(spawnBlockers(15));
            }
            else if (rand == 2)
            {
                StartCoroutine(spawnLongWords(15));
                if (Spawner.difficultyStep > 4)
                    StartCoroutine(spawnChangers(10));
                if (Spawner.difficultyStep > 6)
                    StartCoroutine(spawnBlockers(5));
            }
        }
        else if (LevelsGallery.levelNR > 12)
        {
            if (LevelsGallery.levelNR == 13)
                StartCoroutine(spawnBlockers(cldBlockers));
            else if (LevelsGallery.levelNR == 14)
            {
                StartCoroutine(spawnBlockers(cldBlockers));
                StartCoroutine(spawnChangers(cldChangers));
            }
            else
            {
                StartCoroutine(spawnBlockers(cldBlockers));
                StartCoroutine(spawnChangers(cldChangers));
                StartCoroutine(spawnLongWords(cldLongs));
            }
        }
        else if (LevelsGallery.levelNR > 8)
        {
            if (LevelsGallery.levelNR == 9)
                StartCoroutine(spawnChangers(cldChangers));
            else
            {
                StartCoroutine(spawnChangers(cldChangers));
                StartCoroutine(spawnLongWords(cldLongs));
            }
        }
        else if (LevelsGallery.levelNR > 4) 
        {
            StartCoroutine(spawnLongWords(cldLongs));
        }

        if (Spawner.difficultyStep > barriersStart) 
        {
            int sum = 60 + rateTimeBarriers;
            for (int i = 0; i < nrOfbarriers; i++)
            {
                if (Barriers[i].Timer.text == "0")
                    Barriers[i].Actions(sum);
                else
                    Barriers[i].Timer.text = sum.ToString();
            }
            if (nrOfbarriers < Barriers.Length && Spawner.difficultyStep % 2 == 0 && !LevelsGallery.levelGallery)
            {
                nrOfbarriers++;
            }
            else if (nrOfbarriers < Barriers.Length && LevelsGallery.levelGallery) 
            {
                nrOfbarriers++;
            }
            Debug.Log("Barriers " + nrOfbarriers);
        }
        Debug.Log("order: " + rand);
    }
}
