メニューのボタン
================

button_totitle_normal / _highlighted / _pressed.png（720×170） : 「タイトルに戻る」（紺）
button_restart_normal / _highlighted / _pressed.png（720×170） : 「最初からやり直す」（赤）

  normal      : 通常
  highlighted : マウスが乗っている、またはキーボードで選択中（左右に手裏剣が付く）
  pressed     : 押している間（少し沈んで暗くなる）

Unity の Button での使い方（「ゲームを始める」と同じ）
  Image の Source Image に normal を設定
  Button の Transition を「Sprite Swap」にして
    Highlighted Sprite / Selected Sprite → highlighted
    Pressed Sprite                       → pressed
  文字は画像に含まれているので、子の Text は削除してください。

読み込み設定
  Texture Type : Sprite (2D and UI)
  Compression  : None

色について
  「最初からやり直す」は、進んだ分が消える操作なので、目立つ赤にしています。
  「タイトルに戻る」は紺にして、2つを見分けやすくしています。

----------------------------------------
追加分（メニューボタン・閉じるボタン・パネル）
----------------------------------------

button_menu_normal / _highlighted / _pressed.png（160×160） : ≡ メニューを開くボタン
button_close_normal / _highlighted / _pressed.png（160×160） : × メニューを閉じるボタン
  使い方は上のボタンと同じです（Transition を Sprite Swap）。
  ≡ ボタンは画面の右上に置く想定です。
  × ボタンは、パネルの右上の角に少しはみ出すように置くと分かりやすくなります。

menu_panel.png（1000×680）
  「メニュー」の見出し付きのパネルです。
  上に「タイトルに戻る」「最初からやり直す」のボタンを縦に並べます。
  パネルの後ろに、画面全体を覆う半透明の黒い Image（例：色 R10 G10 B30、A 150）を置くと、
  メニューが開いていることが分かりやすくなり、後ろのボタンも押せなくなります。
  この半透明の黒は、画像を使わず Image の Color だけで作れます。

preview_menu_closed.png : メニューを閉じているときの画面
preview_menu_open.png   : メニューを開いたときの画面
preview_menu_icons.png  : ≡ と × の3状態の一覧
