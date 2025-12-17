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

        // Initialize dimensions and spawn initial clone
        private void Start()
        {
            CalculateDimensions();

            if (spawnNeighborOnStart)
            {
                Vector3 spawnPos = transform.position + Vector3.right * effectiveWidth;
                SpawnClone(spawnPos);
            }
        }

        // Move background and spawn new ones when needed
        private void Update()
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);

            if (transform.localPosition.x <= -effectiveWidth * 0.3f)
            {
                Vector3 spawnPos = transform.position + Vector3.right * (effectiveWidth * 2);
                SpawnClone(spawnPos);

                Destroy(gameObject);
            }
        }

        // Spawn a clone of the background
        void SpawnClone(Vector3 position)
        {
            GameObject clone = Instantiate(gameObject, position, transform.rotation, transform.parent);

            ParallaxBackground cloneScript = clone.GetComponent<ParallaxBackground>();
            if (cloneScript != null)
            {
                cloneScript.spawnNeighborOnStart = false; 
                cloneScript.speed = this.speed;
                cloneScript.widthAdjustment = this.widthAdjustment;
            }

            clone.name = gameObject.name.Replace("(Clone)", "");
        }

        // Calculate background width based on Sprite or UI Rect
        void CalculateDimensions()
        {
            RectTransform rt = GetComponent<RectTransform>();
            if (rt != null)
            {
                width = rt.rect.width * transform.localScale.x;
            }
            else
            {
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
