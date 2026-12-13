using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameControllerScript : MonoBehaviour
{

    public Slider crank;

    public int coal;

    public Sprite[] rocks;


    public int tier = 1;

    public int level = 1;
    public float levelF = 1f;

    public int[] mineval;

    public int id;

    public bool invuln = false;
    public float invulnTimer = 0f;

    public float degradetimer;
    public float clack;

    public AudioClip mineSnd;
    public AudioSource src;

    public TMP_Text levelText;
    public TMP_Text tierText;
    public TMP_Text coalText;

    public Transform rocksT;
    public Vector3 s;

    // Start is called before the first frame update
    void Start()
    {
        tier = 1;
        for (int i = 0; i < mineval.Length; i++) {
            mineval[i] = 2;
        }
        s = rocksT.localScale;
    }

    // Update is called once per frame
    void Update()
    {

        float drainScale = Mathf.Max(1f, level / 2f);

        degradetimer = Time.deltaTime * drainScale * clack;

        if (tier == 100) {
            SceneManager.LoadScene("Win");
        }

        if (!invuln) {
            crank.value -= degradetimer;
        }
        else if (invuln) {
            invulnTimer -= Time.deltaTime;
            if (invulnTimer < 1) {
                invuln = false;
            }
        }

        if (crank.value < 0.2) {
            SceneManager.LoadScene("Dead");
        }

        rocksT.localScale = Vector3.MoveTowards(rocksT.localScale, s, 10f * Time.deltaTime);

        levelText.text = level.ToString();
        coalText.text = coal.ToString();
        tierText.text = tier.ToString();
        clack -= clack * 0.09f;
        if (clack < 0.08f) clack = 0.08f;

    }

    public void mine(string nameD) {
        mineval[id] -= tier;

        Vector3 sc = rocksT.localScale;
        sc.x -= 3f;
        sc.y -= 3f;
        rocksT.localScale = s * 0.8f;


        src.PlayOneShot(mineSnd, 0.5F);

        if (mineval[id] > 0) return;

        if (GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[2] || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[1]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[14]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[15]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[16]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[17]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[18]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[19]
            || GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[20]) {
            coal += 4;
        }
        if (GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[6] ||
            GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[7] ||
            GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[8]) {
            tier += 1;
        }

        if (GameObject.Find(nameD).GetComponent<Image>().sprite == rocks[21]) {
            invuln = true;
            invulnTimer = 5f;
        }
        clack = 0.9f;
        levelF += 0.25f;
        level = Mathf.FloorToInt(levelF);
        GameObject.Find(nameD).GetComponent<Image>().sprite = rocks[Random.Range(0, rocks.Length)];
        mineval[id] = level + 5;
    }

    public void setID(int id) {
        this.id = id;
    }

    public void feed() {
        for (int i = 0; i < coal; i++) {
            if (crank.value + 1 < 11) {
                crank.value += 1;
                coal--;
            }
        }
    }
}
