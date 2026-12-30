セーブポイントの旗・UI文字素材
==============================

読み込み設定（共通）
  Texture Type : Sprite (2D and UI)
  Sprite Mode  : Single
  Filter Mode  : Bilinear
  Compression  : None

セーブポイントの旗
  savepoint_off_256.png / _128.png : まだ通っていない（灰色の旗が下がっている）
  savepoint_on_256.png  / _128.png : 通過済み（赤い旗が上がり、きらめく）
  縦2マス×横1マスの想定です。
    _256（128×256）→ Pixels Per Unit 128
    _128（64×128） → Pixels Per Unit 64
  Pivot は Bottom（下中央）にすると、台座の底を地面に合わせて置けます。
  通過したら SpriteRenderer の sprite を off → on に差し替えてください。
  当たり判定（通過の感知）は、旗の絵より縦長の BoxCollider2D（Is Trigger）を別に付けるのがおすすめです。

文字（UI の Image で使う想定）
  text_gameclear.png            : 「ゲームクリア！！」 1200×240
  text_label_shinchokuritsu.png : 「進捗率」 360×140
  text_label_shinchokudo.png    : 「進捗度」
  text_label_kouryakudo.png     : 「攻略度」
  text_label_kouryakuritsu.png  : 「攻略率」
  ※ ラベルは4種類あります。使うものを1つ選んでください。

数字・小数点・％
  digits/digit_0.png 〜 digit_9.png : 96×128
  digits/digit_dot.png              : 48×128（小数点）
  digits/digit_percent.png          : 120×128（％）
  digits_sheet.png                  : 上の12枚を 0〜9, ., % の順に横に並べたもの
  高さはすべて128で、文字の上下位置もそろっています。
  横に並べるだけで、文字の高さがそろった表示になります。
  数字はすべて同じ幅なので、値が変わっても表示の幅が変わりません（ガタつかない）。

  UI で使う場合:
    Image を「数字の桁数＋小数点＋％」の数だけ横に並べ、
    コードで表示したい文字に対応する Sprite に差し替えます。
    Image の「Set Native Size」を押すと、元の大きさの比率で表示されます。
