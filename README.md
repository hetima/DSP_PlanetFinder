# PlanetFinder 

Mod for Dyson Sphere Program. Needs BepInEx.

This mod adds a window that lists the planets and allows you to search by criteria.

It can be opened from the button that will be added to the panel at the bottom left of the game screen and the bottom right of the star map. It can also be opened with a shortcut (default LCtrl+F). Whether the button is shown or not, and the shortcut can be customized by clicking on the gear icon at the top of the main window.

The scope of the list can be narrowed down by "all star system", "all planets", "current star system", "planets where facilities are being built", "favorited" and "recently visited planets". From there, you can further filter by planet name and which resources are present.  
Resources can be multi-selected by shift-clicking, narrowing down the list of planets that have all the resources.

The display area shows the name of the planet, distance from the current star system, and the actual number of selected resources and approximate number of chunks of veins. A planet icon is shown in front of the name. Hovering the icon or the name shows the planet or star type. For the selected resource the list can show how much has already been mined. A gas resource shows its extraction speed. The power status can also be displayed and switched to resource information by pressing the Tab key. If the electricity supply-demand ratio exceeds 90%, an orange display warns.  
Clicking the magnifying glass button displays the planet in the starmap view.  
Right-clicking a row brings up a panel offering various functions.

## Attention

Information on all planets cannot be retrieved immediately after loading. Information acquisition begins when the game started. This will take some time. Progress will be displayed as the window title until all information has been calculated. Starting with game version 0.10.32.25779, this work is no longer necessary and is available immediately (or performed only once), since the information is stored in the save data.

Favorite feature adds/removes the "★" character directly to the planet name. Manually adding or removing the "★" character will affect this.

![screen shot](https://raw.githubusercontent.com/hetima/DSP_PlanetFinder/main/screen.jpg)


惑星を一覧表示し、条件を指定して検索できるウィンドウを追加するmodです。

ゲーム画面左下のパネルと星図ビューの右下に追加されるボタンから開くことができます。ショートカットでも開くことができます(デフォルトLCtrl+F)。ボタンを表示するかどうか、ショートカットのカスタマイズはメインウィンドウ上部の歯車アイコンから変更できます。

一覧表示する範囲を「すべての星系」「すべての惑星」「現在の星系」「施設を建てている惑星」「お気に入り」「最近訪れた惑星」で絞り込みます。そこから更に惑星の名前や資源でフィルタできます。  
資源はシフトクリックすると複数選択することができ、すべての資源が揃った惑星を絞り込みます。

検索結果表示部分には惑星の名前、現在の星系からの距離、選択した資源の実数とおおまかな鉱脈の数が表示されます。惑星名の前には惑星のアイコンが表示されます。アイコンまたは名前にカーソルを合わせると、惑星や恒星の種類が表示されます。選択した資源は、すでに採掘した量も表示できます。ガス資源は採取速度を表示します。電力の状態も表示でき、Tabキーを押すことで資源の情報と切り替わります。電力需給率が90%を超えていたらオレンジ色の表示で警告します。  
虫眼鏡のボタンをクリックするとその惑星を星図ビューで表示します。  
リストを右クリックすると様々な機能を提供するパネルを表示します。

## ご注意

ロード直後はすべての惑星の情報を取得することができません。ゲーム開始時から情報取得を始めます。これにはしばらく時間がかかります。全情報の算出が完了するまでウィンドウタイトルに進捗が表示されます。ゲームバージョン 0.10.32.25779 以降はセーブデータに情報が保存されるため、この作業はなくなり即座に利用できるようになります（あるいは1回だけ実行されます）。

「お気に入り」機能は惑星名に「★」文字を直接付加します。手動で「★」文字を付加・削除すると「お気に入り」機能に影響します。

