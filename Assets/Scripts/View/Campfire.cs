using DG.Tweening;
using UnityEngine;

namespace Desktop.View
{
    public class Campfire : MonoBehaviour
    {
        [SerializeField] Transform fireTransform;

        public void OnClicked()
        {
            transform.DOPunchRotation(Random.onUnitSphere * 90, 0.5f, 10, 1);
        }
    }
}