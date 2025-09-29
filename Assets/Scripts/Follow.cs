using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{
    public Player player;

    void Update ()
    {
        transform.Translate(new Vector2(1f,0f) * player.speed * Time.deltaTime);
    }
}
