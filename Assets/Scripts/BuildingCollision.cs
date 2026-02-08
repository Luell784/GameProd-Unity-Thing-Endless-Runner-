using UnityEngine;

public class BuildingCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Building"))
        {
            Debug.Log($"911 Happened");
            Crash();
        }
    }
    private void Crash()
    {
        //Will add explosion VFX
        gameObject.SetActive(false);
    }

}
