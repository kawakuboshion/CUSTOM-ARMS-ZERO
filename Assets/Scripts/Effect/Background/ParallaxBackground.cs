using System.Collections.Generic;
using UnityEngine;

namespace Effect.Background
{
    public class ParallaxBackground : MonoBehaviour
    {
        private Transform mainCameraTransform;
        private List<ParallaxLayer> parallaxLayers = new List<ParallaxLayer>();

        void Start()
        {
            // メインカメラのTransformを取得
            if (UnityEngine.Camera.main != null)
            {
                mainCameraTransform = UnityEngine.Camera.main.transform;
            }

            // 自分の子供（下階層）にあるすべての ParallaxLayer を自動検出してリストに登録・初期化
            ParallaxLayer[] layers = GetComponentsInChildren<ParallaxLayer>();
            foreach (var layer in layers)
            {
                layer.Initialize(mainCameraTransform);
                parallaxLayers.Add(layer);
            }

            Debug.Log($"[ParallaxBackground] {parallaxLayers.Count} 個の背景レイヤーを検出・視差スクロールを同期しました。");
        }

        // ガタツキを完全に防ぐためのタイミング制御
        // プレイヤーの物理(FixedUpdate) → カメラの追従(LateUpdate) → 背景のズレ計算(LateUpdateの最後)
        void LateUpdate()
        {
            if (mainCameraTransform == null) return;

            // 登録されたすべての背景層のズレ計算を一斉に実行
            foreach (var layer in parallaxLayers)
            {
                layer.UpdateLayer();
            }
        }
    }
}
