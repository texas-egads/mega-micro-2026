using System.Collections;
using System.Collections.Generic;
// using System.Numerics;
// using Unity.Multiplayer.Center.Common;
// using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

namespace AceFace
{
    public class MotionManager : MonoBehaviour
    {
        public NourritureManager nourritureManager;
        public Animator remy;
        public Transform spawn;
        public RectTransform platter;
        private float space = 5f;

        // [System.Serializable]
        // public class IngrediEntity
        // {
        //     public string name;
        //     public GameObject body;
        // }
        public List<GameObject> prefabs = new List<GameObject>();
        private List<GameObject> lineUp = new List<GameObject>();
        private List<Vector3> targets = new List<Vector3>();
        private Coroutine slide;

        void Awake()
        {
            foreach (Transform child in spawn.transform)
            {
                prefabs.Add(child.gameObject);
            }
        } 

        public void HitDat()
        {
            remy.SetTrigger("BOOM");
            if (lineUp.Count == 0) return;

            if (slide != null)
            {
                StopCoroutine(slide);
                for (int i = 0; i < targets.Count; i++)
                    lineUp[i].transform.position = targets[i];
            }

            GameObject hit = lineUp[0];
            lineUp.RemoveAt(0);
            StartCoroutine(FlyOff(hit));

            targets.Clear();
            foreach (GameObject entity in lineUp)
                targets.Add(entity.transform.position + Vector3.left * space);

            slide = StartCoroutine(SlideUp());
        }
        public void HaltDat()
        {
            StartCoroutine(FlyOff(remy.gameObject));
        }
        public void EatDat()
        {
            StartCoroutine(Nourriture(platter));
        }
        public void LineEmUp(List<NourritureManager.Ingredient> recipe)
        {
            foreach (NourritureManager.Ingredient item in recipe)
            {
                GameObject prefab = prefabs.Find(p => p.name == item.nom);

                Vector3 pos = spawn.position + Vector3.right * space * lineUp.Count;
                if (prefab == null)
                {
                    Debug.LogWarning($"No prefab for '{item.nom}'"); // remove before submitting
                    continue;
                }
                GameObject entity = Instantiate(prefab, pos, Quaternion.identity, transform);
                entity.SetActive(true);
                lineUp.Add(entity);
            }
        }
        IEnumerator SlideUp()
        {
            float speed = space / 0.1f;
            bool moving = true;

            while (moving)
            {
                moving = false;

                for (int i = 0; i < lineUp.Count; i++)
                {
                    Transform t = lineUp[i].transform;
                    t.position = Vector3.MoveTowards(t.position, targets[i], speed * Time.deltaTime);
                    if (t.position != targets[i]) moving = true;
                }

                yield return null;
            }

            slide = null;
        }

        IEnumerator FlyOff(GameObject entity)
        {
            
            Vector3 direction = entity.name == "Rat" ? new Vector3(-1f, 0f, 0f).normalized : new Vector3(1f, 1f, 0f).normalized;
            Vector3 scale = entity.transform.localScale;

            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                entity.transform.position += direction * 20f * Time.deltaTime;
                entity.transform.localScale = Vector3.Lerp(scale, Vector3.zero, t/0.5f);
                entity.transform.Rotate(0f, 0f, 1440f * Time.deltaTime);
                yield return null;
            }

            Destroy(entity);
        }
        IEnumerator Nourriture(RectTransform plate)
        {
            Image sr = plate.Find("Nourriture").GetComponent<Image>();
            CanvasGroup sprite = plate.gameObject.GetComponent<CanvasGroup>();
            Vector2 pos = new Vector2(plate.anchoredPosition.x, 0f);
            sr.sprite = nourritureManager.dish.pic;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                plate.anchoredPosition = Vector2.Lerp(plate.position, pos, t/0.5f);
                sprite.alpha = Mathf.Lerp(0f, 1f, t/0.5f);
                yield return null;
            }
        }

        [System.Serializable]
        public class KeySprite
        {
            public char key;
            public CanvasGroup sprite;
        }

        public List<KeySprite> keySprites;
        public float fadedAlpha = 0.3f;

        public void Highlight(char pressed)
        {
            foreach (KeySprite entry in keySprites)
            {
                bool match = char.ToLower(entry.key) == char.ToLower(pressed);
                entry.sprite.alpha = match ? 1f : fadedAlpha;
            }
        }
    }
}
