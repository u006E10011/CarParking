using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Project
{
    public class DeleteColliders : MonoBehaviour
    {
        [SerializeField] private List<Collider> _colliders = new();
        [SerializeField] private List<GameObject> _gameObject = new();
        [SerializeField] private Dictionary<GameObject, Collider> _removedColliders = new();

        private void Reset() => Get();

        [ContextMenu(nameof(Get))]
        private void Get()
        {
            foreach (Transform child in transform)
                _gameObject.Add(child.gameObject);

            //_gameObject.ForEach(p => _colliders.Add( p.GetComponentsInChildren<Collider>()()));
        }

        [ContextMenu(nameof(Remove))]
        private void Remove()
        {
            _colliders.ForEach(p =>
            {
                _removedColliders.Add(p.gameObject, p);
                DestroyImmediate(p);
            });
        }

        [ContextMenu(nameof(Revet))]
        private void Revet()
        {
            _gameObject.ForEach(p =>
            {
                Collider newCollider = null;
                _removedColliders.TryGetValue(p.gameObject, out newCollider);

                p.gameObject.AddComponent(newCollider.GetType());
            });
        }

    }
}