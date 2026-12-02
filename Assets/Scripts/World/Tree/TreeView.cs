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
        
        public Vector2Int Root { get; private set; }

        public void Setup(Vector2Int root, Trunk trunk, Sprite canopy, bool flip, int height)
        {
            Root = root;

            var isFull = height >= trunk.height;

            trunkRenderer.sprite = isFull ? trunk.sprite : CropTrunk(trunk.sprite, height);

            canopyRenderer.gameObject.SetActive(isFull);
            if (isFull)
            {
                canopyRenderer.sprite = canopy;
                canopyRenderer.transform.localPosition = trunk.canopyAnchor;
            }
            
            var (minX, maxX) = trunk.GetHorizontalRange(height, false);
            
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