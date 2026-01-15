using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class CellScript : MonoBehaviour
{
    public bool isHome = false;
    public bool isDeath = false;
    public bool isActive = false;
    public MatrixGameScript bBTRICKZ;
    int miau;
    bool tocat = false;

    void Start()
    {
        bBTRICKZ = GameObject.Find("graella").GetComponent<MatrixGameScript>();
    }
    void Update()
    {
        if(tocat && !isDeath && !isActive)
        {
            tocat = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collided with " + other.name);
        if (other.CompareTag("Hand"))
        {
            if ((!tocat && isDeath) || (!tocat && isActive))
            {
                tocat = true;
            }
            if (tocat)
            {
                Debug.Log("miau");
                if (isDeath)
                {
                    miau = PlayerPrefs.GetInt("Vides") - 1;
                    PlayerPrefs.SetInt("Vides", miau);
                    //play audio malament
                }
                else if (isActive)
                {
                    miau = PlayerPrefs.GetInt("Score") + 1;
                    PlayerPrefs.SetInt("Score", miau);
                    isActive = false;
                    bBTRICKZ.casellaToux(this.gameObject);
                }

                bBTRICKZ.Toutxmi();
            }

        }
    }
}