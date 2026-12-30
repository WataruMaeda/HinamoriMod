extends "res://BleachMod/Hitsugaya/Character/hitsugaya_combat_sprite.gd"

@export var completed_frames: SpriteFrames
@onready var bankai: AnimatedSprite2D = $"../BankaiSprite"
@onready var standard_frames := bankai.sprite_frames
var active := false
var dead := false
var rescue: Tween

# 救援中も形態が切り替わるため、両方の絵に同じ移動量を適用する。
func play_rescue() -> void:
    if dead:
        return
    _stop_rescue()
    rescue = create_tween()
    rescue.tween_method(_rescue_step, 0.0, 1.0, 0.14).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rescue.tween_interval(0.06)
    rescue.tween_method(_rescue_step, 1.0, 0.0, 0.16).set_trans(Tween.TRANS_SINE)

func _rescue_step(progress: float) -> void:
    offset = Vector2(96.0 * progress, -18.0 * sin(PI * progress))
    bankai.offset = offset

func _stop_rescue() -> void:
    if rescue and rescue.is_valid():
        rescue.kill()
    _rescue_step(0.0)

func _ready() -> void:
    super()
    animation_changed.connect(_forward_motion)
    bankai.animation_finished.connect(_finish_bankai_motion)

func set_bankai(enabled: bool, completed: bool, initial := false) -> void:
    var frames := completed_frames if completed else standard_frames
    # 完成直後の通常卍解の削除通知では変身を再開しない。
    if dead or (active == enabled and (not enabled or bankai.sprite_frames == frames)):
        return
    active = enabled
    if active:
        bankai.stop()
        bankai.sprite_frames = frames
        hide()
        bankai.show()
        bankai.play(&"idle" if initial else &"transform")
    else:
        bankai.play(&"destroy")

func on_death() -> void:
    if dead:
        return
    dead = true
    _stop_rescue()
    active = false
    # 解除演出の途中で死亡した場合は破壊を先頭からやり直さない。
    if not bankai.visible:
        if animation != &"die":
            play(&"die")
    elif bankai.animation != &"destroy":
        bankai.play(&"destroy")

func on_revive(enabled: bool, completed: bool) -> void:
    dead = false
    bankai.stop()
    bankai.hide()
    show()
    play(&"idle")
    set_bankai(enabled, completed, true)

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
