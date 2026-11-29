using UnityEngine;

namespace Client
{
    public class Test : MonoBehaviour
    {
        void Start()
        {
            GameObject skinRes = ResManager.LoadPrefab("tankPrefab");
            GameObject skin = (GameObject)Instantiate(skinRes);
        }

        void Update()
        {
            
        }
    }
}
