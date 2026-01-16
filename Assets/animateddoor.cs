using UnityEngine;

[RequireComponent (typeof(Animator))]
public class animateddoor : MonoBehaviour
{
    private SphereCollider _sphere;
    Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //player entered
            _animator.SetBool("isOpen", true);
            Debug.Log("Player entered");
        }
        
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //player entered
            _animator.SetBool("isOpen", false);
            Debug.Log("player left");
        }

    }
}
