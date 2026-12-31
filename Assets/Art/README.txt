タイトル画面の素材
==================

title_background.png（1920×1080）
  夜の城と山、月、地面、忍者を描いた背景です。文字は入っていません。
  Canvas に全画面の Image として置き、ロゴとボタンを上に重ねます。
  Canvas Scaler を「Scale With Screen Size」、Reference Resolution を 1920×1080 にすると、
  画面の大きさが変わってもこの比率のまま拡大縮小されます。

title_logo.png（1400×520）
  「忍者アクション」のロゴです。背景の上部中央に重ねてください。

button_start_normal.png / _highlighted.png / _pressed.png（720×170）
  「ゲームを始める」ボタンの3つの状態です。
    normal      : 通常
    highlighted : マウスが乗っている、またはキーボードで選択中（左右に手裏剣が付く）
    pressed     : 押している間（少し沈んで暗くなる）

  Unity の Button での使い方:
    Image の Source Image に normal を設定
    Button の Transition を「Sprite Swap」にして、
      Highlighted Sprite / Selected Sprite → highlighted
      Pressed Sprite                       → pressed
    を設定すると、状態に合わせて自動で切り替わります。
  ボタンの文字は画像に含まれているので、子の Text は削除してください。

読み込み設定（共通）
  Texture Type : Sprite (2D and UI)
  Compression  : None（背景も、圧縮すると空のグラデーションに縞が出ることがあります）
  ※ 背景は大きいので、気になる場合は Compression を High Quality にしてください。

preview_title.png
  3つを重ねたときの見え方の確認用です。
