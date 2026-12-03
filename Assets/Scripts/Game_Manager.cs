using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Game_Manager : MonoBehaviour
{
    public TextMeshProUGUI marcadorText;
    public int coinColleted = 0;
    public GameObject coinsCounted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void CollectCoin()
    {
        coinsCounted.transform.GetChild(coinColleted).GetComponent<Image>().color = Color.white;
        coinColleted++;
    }
}
