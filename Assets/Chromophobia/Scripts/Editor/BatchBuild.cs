using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>Linha de comando: Unity -batchmode -quit -projectPath . -executeMethod Chromophobia.EditorTools.BatchBuild.All</summary>
    public static class BatchBuild
    {
        public static void All()
        {
            Stage1Builder.Build();
        }
    }
}
