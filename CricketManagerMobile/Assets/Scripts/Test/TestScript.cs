using UnityEngine;
using Utils;

public class TestScript : MonoBehaviour
{
    void Start()
    {
        var bootstrapper = new Bootstrapper();
        bootstrapper.RunSimulation(2010, 2015);
    }
}
