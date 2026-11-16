  Управление
WASD движение игрока.
ЛКМ стрельба.
1 обычная башня (35 металла).
2  ядовитая башня (55 металла).
3  крио-башня (70 металла).
Металл начисляется за уничтожение врагов.
  Структура сцен и дочерние узлы
GameField.tscn
В Inspector назначены PackedScene: PlayerScene, CoreScene, BasicTowerScene, PoisonTowerScene, FreezeTowerScene, EnemyTurretScene, CrawlerScene. GameField.cs инстанцирует их через Instantiate() и добавляет в корень игрового поля.

Player.tscn
 CollisionShape3D — физическая форма игрока.
 MeshInstance3D — внешний вид.
 HealthComponen — здоровье.
 MoveComponent — перемещение.
 ShootComponent — стрельба; в Inspector назначена сцена пули.
Core.tscn
CollisionShape3D
MeshInstance3D
HealthComponent — здоровье ядра и завершение игры при уничтожении.

Каждая башня — отдельная сцена с дочерними CollisionShape3D, MeshInstance3D, HealthComponent, ShootComponent и VisibilityComponent.
Обычная башня наносит прямой урон.
Ядовитая использует PoisonDamagingComponen.
Крио-башня использует FreezeDamagingComponent.

Сцена снаряда. Скрипт Bullet.cs управляет движением и передаёт попадание компоненту урона.
