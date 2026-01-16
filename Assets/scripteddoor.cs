using UnityEngine;

public class scripteddoor : MonoBehaviour
{
    [SerializeField] 
    Transform doorvisual;
    [SerializeField]
    Vector3 _closedpos;
    [SerializeField]
    Vector3 _openpos;

    Vector3 _targetpos;
    int speed = 5;
    bool _isOpening;
    bool _isClosing;

    [SerializeField]
    AnimationCurve _animationCurve;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //this is for later
        float timertime = 0.05f;
        float _ypos = _animationCurve.Evaluate(timertime);

        if( !_isOpening && !_isClosing)
        {
            return;
        } 
     
        
        doorvisual.transform.localPosition = Vector3.MoveTowards(doorvisual.transform.localPosition, _targetpos, speed * Time.deltaTime);
        if (Vector3.Distance(doorvisual.transform.localPosition, _targetpos) < 0.01)
        {
            bool _isOpening = false;
            bool _isClosing = false;

        } 

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isOpening = true;
            _isClosing = false;
            Debug.Log("entered");
            _targetpos = _openpos;
            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isClosing = true;
            _isOpening = false;
            Debug.Log("left");
            _targetpos = _closedpos;

        }

    }
}
