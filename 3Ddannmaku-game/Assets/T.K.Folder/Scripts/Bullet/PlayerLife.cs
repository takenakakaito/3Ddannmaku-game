using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    private int playerlife = 3;
    // Update is called once per frame
    void Update()
    {

        if (playerlife <= 0)
        {

        }
    }
    public void Damage()
    {
        playerlife = -1;
    }
}
