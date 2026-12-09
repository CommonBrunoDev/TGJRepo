using System;
using TMPro;
using UnityEngine;

public class scr_player_interface : Singleton<scr_player_interface>
{
    [SerializeField] private TextMeshProUGUI grassLabel;
    
    public float grassTimer = 0;

    private void Update()
    {
        if (grassTimer > 0)
        {
            grassTimer -= Time.deltaTime;
            grassLabel.color = new Color(1, 1, 1, grassTimer);
        }
    }
}
