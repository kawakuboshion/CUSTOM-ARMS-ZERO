# [CUSTOM ARMS: ZERO]

360度全方位から迫りくる宇宙艦隊を撃破し、全20宙域の制覇を目指す2Dスペース・カスタムシューティングゲームです。  
ステージ進行に応じて解放される多彩な「弾種」「発射パターン」「スキル」「必殺技」を自由に組み合わせ、自分だけの最強機体を構築して戦います。

---

## ゲームの特徴 (Features)

* **360度全方位の宇宙ドッグファイト**
  * 円形の戦闘フィールドを自由に旋回・移動し、全周囲から襲来する敵機や巨大ボス戦艦を撃破します。
* **自由度の高い機体カスタマイズ＆アンロックシステム**
  * **弾種（6種）**: 通常弾、追尾弾、貫通弾、各種分裂弾（通常・追尾・貫通）
  * **発射パターン（複数種）**: 1Way、3Way、5Way、全方位弾幕、ショットガン拡散（Scatter）など
  * **スキル＆必殺技（複数種）**: 弾消しパルス、重力ウェル設置、リペア（回復）、反射シールド、支援ドローン展開、タイムスロー（時間減速）、画面全体ボム、オーバードライブなど
  * ステージをクリアするごとに新たな装備がアンロックされ、カスタマイズ画面から自由に組み替え可能です。
* **全20ステージ構成 ＆ 24種類の敵艦隊**
  * 18種類の雑魚機と6種類の大型ボス戦艦が登場し、5ステージごとに強力なボス戦が待ち受けています。
  * ステージ進行に応じた難易度スケーリング機能を搭載しています。

---

## 操作方法 (Controls)

| アクション | キーボード / マウス |
| :--- | :--- |
| **移動 / 旋回** | `W` `A` `S` `D` / 方向キー |
| **ショット（攻撃）** | `Space` / 左クリック |
| **スキル発動** | `E` |
| **必殺技発動** | `Q` |
| **ポーズ（一時停止）** | `Esc` | 

---

## 開発環境・技術スタック (Tech Stack)

* **ゲームエンジン**: Unity (6000.x / 2022.3 LTS 等)
* **言語**: C#
* **主な使用機能・設計**:
  * **Addressables**: ステージタイムラインJSON、敵マスターデータ、アビリティ・パターンの非同期ロードとメモリ管理
  * **VFX Graph**: スキルや必殺技の効果範囲（Radius）と動的に連動するパーティクル演出
  * **Audio Mixer**: Master / BGM / SE の個別音量調整とセーブ、タイムスロー・ポーズ中のローパスフィルター（スナップショット遷移）演出
  * **Object Pooling**: 弾薬やエフェクトの再利用によるGC負荷の軽減
  * **Data-Driven Design (データ駆動設計)**: JSONによる敵AIステートマシン・ステージ出現タイムラインの外部制御、ScriptableObjectによるアビリティ・弾幕の拡張性確保

---

## ディレクトリ構成 (Directory Structure)

```text
Assets/
└── Scripts/
    ├── Ability/       # スキル・必殺技のデータ定義と実行処理（重力場、シールド、時間操作等）
    ├── Bullet/        # 弾の基底クラスおよび各種派生弾（追尾、貫通、分裂）
    ├── Common/        # オブジェクトプール、サウンドマネージャー、共通インターフェース
    ├── Enemy/         # 敵AIステートマシン（追跡、波移動、狙撃、アビリティ発動）とスポナー
    ├── Pattern/       # 発射パターン定義（ScriptableObject）
    ├── Player/        # プレイヤーの移動制御、射撃、ステータス管理
    ├── System/        # ゲーム進行管理、セーブ＆ロード、シーン遷移制御
    └── UI/            # HUD（ボスHPバー、クールタイムゲージ）、カスタマイズ・リザルト画面
```

---

## クレジット・使用アセット (Credits)

### BGM
* **タイトル画面**: Deckrail / shimtone (OpenTracks)
* **ステージ選択画面**: Street Cutout / shimtone (OpenTracks)
* **ステージ**: Deceit Dance / shimtone (OpenTracks)
* **ボス**: Mechanical Runner / MFP【Marron Fields Production】 (OpenTracks)
* **クリア画面**: Music has not died / 蒲鉾さちこ (OpenTracks)
* **ゲームオーバー画面**: Ancient memories / 蒲鉾さちこ (OpenTracks)
* **エンディング**: Kuru kuru world / 蒲鉾さちこ (OpenTracks)

### Sound Effects
* **爆発・着弾**: 爆発・着弾 / Causality Sound (OpenTracks)
* **カスタマイズ解放**: ミニファンファーレ / 稿屋 隆 (OpenTracks)
* **ボス前アラーム音**: 警告ブザー音 / NaruIDEA (OpenTracks)
* **フィールド・バリア演出**: Force Field - Sci-Fi Collection / Alpine Audio
* **UI操作音**: SCI-FI User Interface SFX / Sound Works 12

### Graphics & Fonts
* **背景**: Dynamic Space Background Lite / DinV Studio
* **プレイヤー機体**: Void - Main Ship / David (Foozle)
* **敵機体・戦艦**: "Space Ship Construction Kit" by Skorpio licensed [CC-BY-SA 3.0](https://creativecommons.org) or [GPL 3.0](https://gnu.org): https://opengameart.org
* **UIデザイン・UIフォント**: Sci-fi GUI skin / 3d.rina
* **矢印素材**: NUREYON
* **アイコン素材**: ICOON MONO
* **日本語用フォント**: 廻想体 ネクスト ユーピー / もじワク研究

### AI Assistance
* **Gemini**: 設計の相談、スクリプトの実装、データ作成

---

## 制作者 (Author)

* **shion**
