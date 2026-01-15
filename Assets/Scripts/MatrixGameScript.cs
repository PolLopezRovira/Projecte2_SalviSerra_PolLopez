using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class MatrixGameScript : MonoBehaviour
{
    public int rows = 7;
    public int home = 10;

    public Material[] Material;
    public List<List<GameObject>> graella = new List<List<GameObject>>();
    public float espai = 1f;
    public GameObject prefab;
    private int rowdeath = 0;
    private float moveTimer = 2.0f;

    private float puntsTimer = 5.0f;

    static System.Random rand = new System.Random();

    public Transform leftFoot;
    public Transform rightFoot;
    public Transform leftcub;
    public Transform rightcub;

    private int rowrand;
    private int colrand;
    private int movingRowIndex = -1;
    public TextMeshProUGUI scoreText;
    private float timer = 2f;
    private bool haAcabat = true;
    bool altura = false;

    public GameObject panelUI;


    void Start()
    {
        GenerarGraella();
        Vector3 leftPos = leftFoot.position;
        Vector3 rightPos = rightFoot.position;
    }

    void GenerarGraella()
    {
        
        borrarGraella();

        graella = new List<List<GameObject>>();

        // 🔹 Mida total (en unitats) de la graella
        float totalWidth = (rows - 1) * espai;
        float totalHeight = (rows - 1) * espai;

        // 🔹 Offset per centrar-la al pivot del pare (0,0,0 del empty)
        float offsetX = totalWidth / 2f;
        float offsetZ = totalHeight / 2f;

        for (int y = 0; y < rows; y++)
        {
            List<GameObject> fila = new List<GameObject>();

            for (int x = 0; x < rows; x++)   // si un dia tens cols, aquí seria cols
            {
                float posX = x * espai - offsetX;
                float posZ = y * espai - offsetZ;

                Vector3 localPos = new Vector3(posX, 0f, posZ);

                //instanciem com a fill i li posem la POSICIÓ LOCAL
                GameObject obj = Instantiate(prefab, transform);
                obj.transform.localPosition = localPos;

                fila.Add(obj);
            }

            graella.Add(fila);
        }

        //Reset d’estats
        rowdeath = 0;
        movingRowIndex = -1;
        moveTimer = 2.0f;
        puntsTimer = 5.0f;

        //nombre de caselles home: N + 3 + (N-7)*2
        int midaCostat = rows; // ara mateix és quadrada
        int home = midaCostat + 3 + (midaCostat - 7) * 2;
        home = Mathf.Clamp(home, 0, rows * rows);

        //Posar caselles home random
        for (int k = 0; k < home; k++)
        {
            rowrand = rand.Next(0, rows);
            colrand = rand.Next(0, rows);

            while (graella[rowrand][colrand].GetComponent<CellScript>().isHome)
            {
                rowrand = rand.Next(0, rows);
                colrand = rand.Next(0, rows);
            }

            graella[rowrand][colrand].GetComponent<CellScript>().isHome = true;
            graella[rowrand][colrand].GetComponent<MeshRenderer>().material = Material[1];
        }
        MovePunts();
    }

    public void Toutxmi()
    {
        scoreText.text = "Score: " + PlayerPrefs.GetInt("Score") + "  Vides: " + PlayerPrefs.GetInt("Vides");
        //if(PlayerPrefs.GetInt("Vides")<=0){}
        Debug.Log("Score: " + PlayerPrefs.GetInt("Score") + "  Vides: " + PlayerPrefs.GetInt("Vides"));
    }

    public void Altura()
    {
        if (altura)
        {
            panelUI.SetActive(false);
            float altura = leftFoot.transform.position.y + 0.1f;
            leftcub.transform.position = new Vector3(leftcub.transform.position.x, rightcub.transform.position.y - altura, leftcub.transform.position.z);
            rightcub.transform.position = new Vector3(rightcub.transform.position.x, rightcub.transform.position.y - altura, rightcub.transform.position.z);
            GenerarGraella();
            PlayerPrefs.SetInt("Score", 0);
            PlayerPrefs.SetInt("Vides", 3);
        }
        else
        {
            haAcabat = false;
        }

    }


    void borrarGraella()
    {

        if (graella != null)
        {
            for (int y = 0; y < graella.Count; y++)
            {
                for (int x = 0; x < graella[y].Count; x++)
                {
                    if (graella[y][x] != null)
                        Destroy(graella[y][x]);
                }
            }
        }
        graella = new List<List<GameObject>>();
    }

    void Update()
    {
        MoveRow();
        if (!haAcabat)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                haAcabat = true;
                altura = true;
                Altura();
                Debug.Log("Has acabat! Prem per reiniciar.");
            }
        }


    }


    void MovePunts()
    {
        rowrand = rand.Next(0, rows);
        colrand = rand.Next(0, rows);
        for (int k = 0; k < rand.Next(5, 10); k++)
        {
            while (graella[rowrand][colrand].GetComponent<CellScript>().isActive || graella[rowrand][colrand].GetComponent<CellScript>().isHome)
            {
                rowrand = rand.Next(0, rows);
                colrand = rand.Next(0, rows);
            }
            graella[rowrand][colrand].GetComponent<CellScript>().isActive = true;
            graella[rowrand][colrand].GetComponent<MeshRenderer>().material = Material[2];
        }
    }
    public void casellaToux(GameObject cell)
    {
        cell.GetComponent<MeshRenderer>().material = Material[0];
        rowrand = rand.Next(0, rows);
        colrand = rand.Next(0, rows);
        while (graella[rowrand][colrand].GetComponent<CellScript>().isActive || graella[rowrand][colrand].GetComponent<CellScript>().isHome || graella[rowrand][colrand].GetComponent<CellScript>().isDeath)
        {
            rowrand = rand.Next(0, rows);
            colrand = rand.Next(0, rows);
        }
        graella[rowrand][colrand].GetComponent<CellScript>().isActive = true;
        graella[rowrand][colrand].GetComponent<MeshRenderer>().material = Material[2];
    }
    void MoveRow()
    {
        moveTimer -= Time.deltaTime;
        if (moveTimer <= 0.0f)
        {
            moveTimer = 1f;
            movingRowIndex++;
            for (int k = 0; k < rows; k++)
            {
                for (int s = 0; s < rows; s++)
                {
                    if (graella[k][s].GetComponent<CellScript>().isDeath)
                    {
                        graella[k][s].GetComponent<CellScript>().isDeath = false;
                        graella[k][s].GetComponent<MeshRenderer>().material = Material[0];
                    }
                }
            }
            if (movingRowIndex >= rows) movingRowIndex = 0;
            for (int s = 0; s < rows; s++)
            {
                if (!graella[movingRowIndex][s].GetComponent<CellScript>().isHome)
                {
                    graella[movingRowIndex][s].GetComponent<CellScript>().isDeath = true;
                    graella[movingRowIndex][s].GetComponent<MeshRenderer>().material = Material[3];
                    //pintar cel·la de vermell
                }
            }
        }
    }
    public void SetRotationY(float angle)
    {
        transform.rotation = Quaternion.Euler(0f, angle, 0f);
    }

    public void SetScale(float scale)
    {
        transform.localScale = new Vector3(1, 0, 1) * scale;
    }

    public void SetGridSize(int size)
    {
        rows = size;
    }
}



