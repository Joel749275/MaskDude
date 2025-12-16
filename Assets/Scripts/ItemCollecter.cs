using TMPro;
using UnityEngine;

public class ItemCollecter : MonoBehaviour
{
    [SerializeField] private AudioSource fruitSound;
    [SerializeField] private TextMeshProUGUI text;
    private int points = 0;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Fruit")
        {
            Destroy(collision.gameObject);
            points++;
            text.text = "Points: " + points;
            fruitSound.Play();
        }
    }

}
