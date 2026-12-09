using System;
using UnityEngine;

public enum CollectibleType //Cilinder parts and music box
{
    Cilinder,
    MusicBox
}
public class Collectible : MonoBehaviour
{
    [SerializeField] private CollectibleType _collectible;
    private bool isActive = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isActive)
        {
            if (other.CompareTag("Player"))
            {
                StartCoroutine(scr_GameManager.Instance.SceneCoroutine());
                isActive = false;
            }
        }
    }

    private void Update()
    {
        if (isActive)
        {
            transform.LookAt(scr_PlayerController.Instance.transform.position);
            transform.rotation = Quaternion.Euler(new Vector3(0, transform.rotation.eulerAngles.y, 0));
        }
    }
}
