using Chromophobia.Core;
using Chromophobia.Paint;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.EditorTools
{
    /// <summary>Porta de cor com gema receptora e projetor fixo para o puzzle.</summary>
    public static class PuzzleBuilder
    {
        public static ColorDoor Door(Transform parent, string name, Vector2 center, Vector2 size, PaintColor required, Vector2 gemPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;

            // A porta mantém a cor real (material padrão): é a dica de qual mistura ela pede.
            Color doorColor = required.ToColor() * 0.75f;
            doorColor.a = 1f;
            GameObject door = Kit.Block(go.transform, "Door", center, size, doorColor, 2);
            door.AddComponent<BoxCollider2D>();
            door.layer = LayerMask.NameToLayer(ProjectCheck.LayerWall);
            door.AddComponent<ShadowCaster2D>().castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;

            var receiver = new GameObject("Receiver").transform;
            receiver.SetParent(go.transform, false);
            receiver.position = gemPos;
            Kit.Block(receiver, "Pedestal", gemPos, new Vector2(0.6f, 0.6f), new Color(0.25f, 0.25f, 0.27f), 4);
            GameObject gem = Kit.Block(receiver, "Gem", gemPos, new Vector2(0.42f, 0.42f), new Color(0.25f, 0.25f, 0.25f), 5, PlaceholderSprites.Circle);
            Kit.Block(receiver, "Hint", gemPos + new Vector2(0f, -0.45f), new Vector2(0.5f, 0.1f), doorColor, 5);

            var cd = go.AddComponent<ColorDoor>();
            cd.Configure(required, receiver, gem.GetComponent<SpriteRenderer>(), door.GetComponent<SpriteRenderer>());
            EditorUtility.SetDirty(cd);
            return cd;
        }

        /// <summary>Projetor em <paramref name="pos"/> apontado para <paramref name="aimAt"/>.</summary>
        public static LightProjector Projector(Transform parent, string name, Vector2 pos, Vector2 aimAt, PaintColor color,
            float range, float angle)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Vector2 dir = (aimAt - pos).normalized;
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(0.7f, 0.7f); // layer Default: bloqueia passagem, não a luz

            Kit.Block(go.transform, "Base", pos, new Vector2(0.7f, 0.7f), new Color(0.2f, 0.2f, 0.22f), 5)
                .transform.localRotation = Quaternion.identity;
            GameObject lens = Kit.Block(go.transform, "Lens", pos, new Vector2(0.45f, 0.3f), color.ToColor(), 6, PlaceholderSprites.Circle);
            lens.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            lens.transform.localRotation = Quaternion.identity;

            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.pointLightOuterRadius = range;
            light.pointLightInnerRadius = 0.3f;
            light.intensity = 1.2f;
            light.falloffIntensity = 0.5f;
            light.shadowsEnabled = true;

            var p = go.AddComponent<LightProjector>();
            p.Configure(color, range, angle, light);
            EditorUtility.SetDirty(p);
            return p;
        }
    }
}
