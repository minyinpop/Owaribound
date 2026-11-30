using UnityEngine;
using World.Configs.Tree;

namespace World.Tree
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class TreeView : MonoBehaviour
    {
        [field: Header("貼圖組件")]
        [field: SerializeField] private SpriteRenderer trunkRenderer;
        [field: SerializeField] private SpriteRenderer canopyRenderer;

        private const float TrunkHalfWidth = .4f;

        public void Setup(Trunk trunk, Sprite canopy, bool flip, int height)
        {
            var isFull = height >= trunk.height;

            trunkRenderer.sprite = isFull ? trunk.sprite : CropTrunk(trunk.sprite, height);

            canopyRenderer.gameObject.SetActive(isFull);
            if (isFull)
            {
                canopyRenderer.sprite = canopy;
                canopyRenderer.transform.localPosition = trunk.canopyAnchor;
            }
            
            var t = (float)height / trunk.height;
            var topX = trunk.canopyAnchor.x * t * t;
            var minX = Mathf.Min(0, topX) - TrunkHalfWidth;
            var maxX = Mathf.Max(0, topX) + TrunkHalfWidth;
            
            var box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(maxX - minX, height);
            box.offset = new Vector2((minX + maxX) / 2, height / 2f);

            transform.localScale = new Vector3(flip ? -1 : 1, 1, 1);
        }

        private Sprite CropTrunk(Sprite source, int height)
        {
            var rect = source.rect;
            var ppu = source.pixelsPerUnit;
            rect.height = Mathf.Min(rect.height, height * ppu);
            return Sprite.Create(source.texture, rect, new Vector2(.5f, 0), ppu);
        }
    }
}