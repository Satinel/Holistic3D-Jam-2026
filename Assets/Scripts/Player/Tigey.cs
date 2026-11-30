using UnityEngine;

public class Tigey : MonoBehaviour
{
    [SerializeField] int _moneyValue = 50;
    [SerializeField] TigeyText _tigeyTextPrefab;

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(PlayerDetector.PLAYER_TAG))
        {
            if(other.TryGetComponent(out Wallet wallet))
            {
                wallet.GainMoney(_moneyValue);
                Instantiate(_tigeyTextPrefab);
                Destroy(gameObject);
            }
        }
    }
}
