using System.Collections.Generic;
using System.IO;
using Chromophobia.Core;
using UnityEditor;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Desenha por código a pixel art placeholder dos personagens (16×24, vista 3/4, olhando para a direita).
    /// Cada letra do mapa é uma cor da paleta; '.' é transparente. Para trocar pela arte final,
    /// basta arrastar outros sprites no asset Settings/CharacterArt.
    /// </summary>
    public static class CharacterSprites
    {
        public const string Folder = EditorUtils.Root + "/Art/Characters";
        public const string ArtPath = EditorUtils.Settings + "/CharacterArt.asset";
        private const int PixelsPerUnit = 16;

        // Emitê: cabelo bagunçado, casaco cinza, cachecol amarelo (a única cor dele).
        private static readonly string[] Emite =
        {
            "................",
            "......KKKK......",
            "....KKHHHHKK....",
            "...KHHHHHHHHK...",
            "..KHHHHHHHHHHK..",
            "..KHHSSSSSHHHK..",
            "..KHSSSSSSSSHK..",
            "..KSSSSSESSESK..",
            "..KSSSSSESSESK..",
            "..KSSSSSSSSSSK..",
            "...KsSSSSSSssK..",
            "....KKsssssKK...",
            "...KYYYYYYYYK...",
            "..KCYYYYYYYYCK..",
            ".KCCCCCCCYYCCCK.",
            ".KCCCCCCCYYCCCK.",
            ".KScCCCCCCCCcSK.",
            ".KSKCCCCCCCCKSK.",
            "..K.KccccccK.K..",
            "....KPPKKPPK....",
            "....KPPKKPPK....",
            "....KPPKKPPK....",
            "...KBBBKKBBBK...",
            "...KKKKKKKKKK...",
        };

        private static readonly Dictionary<char, Color32> EmitePalette = new()
        {
            ['K'] = new Color32(26, 26, 31, 255), ['H'] = new Color32(43, 38, 48, 255),
            ['S'] = new Color32(232, 201, 168, 255), ['s'] = new Color32(201, 165, 133, 255),
            ['E'] = new Color32(26, 26, 31, 255), ['C'] = new Color32(90, 96, 112, 255),
            ['c'] = new Color32(69, 74, 87, 255), ['Y'] = new Color32(232, 192, 64, 255),
            ['P'] = new Color32(51, 52, 61, 255), ['B'] = new Color32(31, 31, 36, 255),
        };

        // Doutor da Peste: chapéu de aba larga, máscara de bico, lentes vermelhas, manto escuro.
        private static readonly string[] PlagueDoctor =
        {
            "................",
            ".....KKKKKK.....",
            "....KTTTTTTK....",
            "....KTTTTTTK....",
            "....KttttttK....",
            ".KKKTTTTTTTTKKK.",
            ".KTTTTTTTTTTTTK.",
            "..KKKMMMMMMKKK..",
            "....KMMGMMGMK...",
            "....KMMMMMMMMKK.",
            "....KMMMMMMMMMMK",
            "....KmMMMMMMmKK.",
            "....KKmmmmmmK...",
            "...KRRRRRRRRRK..",
            "..KRRrRRRRRrRRK.",
            "..KRRrRRRRRrRRK.",
            ".KLRRrRRRRRrRLK.",
            ".KLKRrRRRRRrKLK.",
            "..K.KRRRRRRRK.K.",
            "...KRRRRRRRRRK..",
            "...KRRRRRRRRRK..",
            "..KRRRRRRRRRRRK.",
            "..KRRRRRRRRRRRK.",
            "..KKKKKKKKKKKKK.",
        };

        private static readonly Dictionary<char, Color32> DoctorPalette = new()
        {
            ['K'] = new Color32(10, 10, 12, 255), ['T'] = new Color32(20, 20, 24, 255),
            ['t'] = new Color32(58, 58, 68, 255), ['M'] = new Color32(216, 210, 192, 255),
            ['m'] = new Color32(168, 162, 144, 255), ['G'] = new Color32(200, 40, 40, 255),
            ['R'] = new Color32(37, 37, 44, 255), ['r'] = new Color32(52, 52, 62, 255),
            ['L'] = new Color32(74, 58, 48, 255),
        };

        // Pessoa real: cores quentes, sorrindo e acenando.
        private static readonly string[] RealPerson =
        {
            "................",
            "......KKKK......",
            "....KKHHHHKK....",
            "...KHHHHHHHHK...",
            "..KHHHHHHHHHHK..",
            "..KHSSSSSSSSHKKK",
            "..KSSSSSESSESKSK",
            "..KSSSSSESSESKSK",
            "..KSSSSSSSSSSKJK",
            "...KSSSSOOOSKJK.",
            "....KKSSSSSKJK..",
            "...KJJJJJJJJJK..",
            "..KJJjJJJJjJJK..",
            ".KSKJjJJJJjJK...",
            ".KSKJjJJJJjJK...",
            "..KKJJJJJJJJK...",
            "....KjjjjjjK....",
            "....KPPKKPPK....",
            "....KPPKKPPK....",
            "....KPPKKPPK....",
            "....KPPKKPPK....",
            "...KBBBKKBBBK...",
            "...KKKKKKKKKK...",
            "................",
        };

        private static readonly Dictionary<char, Color32> PersonPalette = new()
        {
            ['K'] = new Color32(40, 28, 24, 255), ['H'] = new Color32(107, 68, 40, 255),
            ['S'] = new Color32(240, 200, 160, 255), ['E'] = new Color32(40, 28, 24, 255),
            ['O'] = new Color32(170, 70, 70, 255), ['J'] = new Color32(224, 122, 58, 255),
            ['j'] = new Color32(192, 96, 42, 255), ['P'] = new Color32(58, 90, 144, 255),
            ['B'] = new Color32(60, 40, 30, 255),
        };

        [MenuItem("Tools/Chromophobia/Gerar Sprites dos Personagens")]
        public static void FromMenu()
        {
            CharacterArt art = GetArt(forceRegenerate: true);
            Selection.activeObject = art;
            Debug.Log("[Chromophobia] Sprites dos personagens gerados em " + Folder);
        }

        /// <summary>Asset CharacterArt com os campos vazios preenchidos pela pixel art gerada.</summary>
        public static CharacterArt GetArt(bool forceRegenerate = false)
        {
            var art = EditorUtils.LoadOrCreate<CharacterArt>(ArtPath);
            if (art.emite == null || forceRegenerate) art.emite = Generate("Emite", Emite, EmitePalette);
            if (art.plagueDoctor == null || forceRegenerate) art.plagueDoctor = Generate("PlagueDoctor", PlagueDoctor, DoctorPalette);
            if (art.realPerson == null || forceRegenerate) art.realPerson = Generate("RealPerson", RealPerson, PersonPalette);
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            return art;
        }

        /// <summary>Escala para que um sprite de qualquer tamanho fique com a altura configurada.</summary>
        public static float ScaleFor(Sprite sprite, float height) =>
            sprite != null && sprite.bounds.size.y > 0f ? height / sprite.bounds.size.y : 1f;

        private static Sprite Generate(string name, string[] map, Dictionary<char, Color32> palette)
        {
            EditorUtils.EnsureFolder(Folder);
            string path = $"{Folder}/{name}.png";
            int w = map[0].Length, h = map.Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color32[w * h];
            for (int row = 0; row < h; row++)
            {
                if (map[row].Length != w) Debug.LogError($"[Chromophobia] {name}: linha {row} com {map[row].Length} colunas (esperado {w}).");
                for (int x = 0; x < w && x < map[row].Length; x++)
                {
                    char ch = map[row][x];
                    // A linha 0 do mapa é o topo; na textura o y 0 é embaixo.
                    px[(h - 1 - row) * w + x] = palette.TryGetValue(ch, out Color32 c) ? c : new Color32(0, 0, 0, 0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);

            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = PixelsPerUnit;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            // Pivô nos pés: agachar/balançar não "flutua" o personagem.
            var settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
