extends "res://BleachMod/Hitsugaya/Character/hitsugaya_combat_sprite.gd"

@onready var bankai: AnimatedSprite2D = $"../BankaiSprite"
var active := false
var dead := false

func _ready() -> void:
    super()
    animation_changed.connect(_forward_motion)
    bankai.animation_finished.connect(_finish_bankai_motion)

func set_bankai(enabled: bool, initial := false) -> void:
    if dead or active == enabled:
        return
    active = enabled
    if active:
        hide()
        bankai.show()
        bankai.play(&"idle" if initial else &"transform")
    else:
        bankai.play(&"destroy")

func on_death() -> void:
    if dead:
        return
    dead = true
    active = false
    # 解除演出の途中で死亡した場合は破壊を先頭からやり直さない。
    if not bankai.visible:
        if animation != &"die":
            play(&"die")
    elif bankai.animation != &"destroy":
        bankai.play(&"destroy")

func on_revive(enabled: bool) -> void:
    dead = false
    bankai.stop()
    bankai.hide()
    show()
    play(&"idle")
    set_bankai(enabled, true)

func _forward_motion() -> void:
    if animation == &"die":
        on_death()
    elif active and animation in [&"attack", &"block", &"hurt"]:
        bankai.stop()
        bankai.play(animation)

func _finish_bankai_motion() -> void:
    if bankai.animation == &"destroy":
        bankai.hide()
        show()
        # 本体側の死亡トリガーが先に来ても通常死亡を最初から見せる。
        stop()
        play(&"die" if dead else &"idle")
    elif active:
        bankai.play(&"idle")
