using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>
    /// Sprites dos personagens. Para usar a arte final: arraste os sprites aqui e rode de novo
    /// o "Criar Cena de Teste" (os prefabs leem este asset). Campos vazios = pixel art gerada.
    /// Assets > Create > Chromophobia > Character Art.
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterArt", menuName = "Chromophobia/Character Art")]
    public class CharacterArt : ScriptableObject
    {
        [Tooltip("Emitê (olhando para a direita; o jogo espelha para a esquerda).")]
        public Sprite emite;
        [Tooltip("Doutor da Peste: o 'monstro' que o Emitê enxerga.")]
        public Sprite plagueDoctor;
        [Tooltip("A pessoa real revelada pelo facho concentrado.")]
        public Sprite realPerson;
        [Tooltip("Altura dos personagens em unidades do mundo.")]
        [Min(0.1f)] public float characterHeight = 1.5f;
    }
}
