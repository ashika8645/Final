using UnityEngine;

namespace Environment
{
    public class ParallaxBackground : MonoBehaviour
    {

        [Header("Settings")]
        public float speed = 2f;
        public float widthAdjustment = -0.1f;
        public bool spawnNeighborOnStart = true; 
        private float width;
        private float effectiveWidth;

        private void Start()
        {
            CalculateDimensions();

            if (spawnNeighborOnStart)
            {
                // Clone the first neighbor immediately behind this one
                Vector3 spawnPos = transform.position + Vector3.right * effectiveWidth;
                SpawnClone(spawnPos);
            }
        }

        private void Update()
        {
            // 1. Move
            transform.Translate(Vector3.left * speed * Time.deltaTime);

            if (transform.localPosition.x <= -effectiveWidth * 0.3f)
            {
                Vector3 spawnPos = transform.position + Vector3.right * (effectiveWidth * 2);
                SpawnClone(spawnPos);

                // Goodbye
                Destroy(gameObject);
            }
        }

        void SpawnClone(Vector3 position)
        {
            GameObject clone = Instantiate(gameObject, position, transform.rotation, transform.parent);

            ParallaxBackground cloneScript = clone.GetComponent<ParallaxBackground>();
            if (cloneScript != null)
            {
                cloneScript.spawnNeighborOnStart = false; // Important: Stop infinite recursion
                cloneScript.speed = this.speed;
                cloneScript.widthAdjustment = this.widthAdjustment;
            }

            // Name it nicely to avoid (Clone)(Clone)(Clone)
            clone.name = gameObject.name.Replace("(Clone)", "");
        }

        void CalculateDimensions()
        {
            RectTransform rt = GetComponent<RectTransform>();
            if (rt != null)
            {
                // UI Canvas
                // Need to consider scale if UI is scaled
                width = rt.rect.width * transform.localScale.x;
            }
            else
            {
                // Sprite
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    width = sr.bounds.size.x;
                }
            }

            effectiveWidth = width + widthAdjustment;
        }
    }
}
